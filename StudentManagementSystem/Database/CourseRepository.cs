using System;
using System.Configuration;
using System.Data;
using MySqlConnector;
using StudentManagementSystem.Model;

namespace StudentManagementSystem
{
    public class CourseRepository
    {
        private readonly string connString;

        public CourseRepository()
        {
            string baseConn = ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' was not found. Check App.config and Secrets.config.");

            connString = baseConn.Contains("AllowUserVariables", StringComparison.OrdinalIgnoreCase)
                ? baseConn
                : baseConn.TrimEnd(';') + ";AllowUserVariables=True;";
        }

        public bool ExistsById(int courseId)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                const string query = "SELECT COUNT(*) FROM Courses WHERE courseId = @courseId";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@courseId", courseId);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public int? Insert(Course c, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    // Kuhaon ang userId sa naka-login nga Admin o RegistrarStaff
                    int? activeUserId = c.CreatedBy ?? User.CurrentLoggedInUser?.UserId;

                    // I-pass sa MySQL session variable para mabasa sa trg_courses_before_insert
                    using (MySqlCommand sessionCmd = new MySqlCommand("SET @current_user_id = @userId;", conn))
                    {
                        sessionCmd.Parameters.AddWithValue("@userId",
                            activeUserId.HasValue ? (object)activeUserId.Value : DBNull.Value);
                        sessionCmd.ExecuteNonQuery();
                    }

                    // Ang trigger na ang automatic mo-fill sa createdBy
                    const string query = @"
                        INSERT INTO Courses
                            (courseCode, courseName, description, units, department)
                        VALUES
                            (@courseCode, @courseName, @description, @units, @department)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@courseCode", c.CourseCode.Trim());
                        cmd.Parameters.AddWithValue("@courseName", c.CourseName.Trim());
                        cmd.Parameters.AddWithValue("@description",
                            string.IsNullOrWhiteSpace(c.Description) ? (object)DBNull.Value : c.Description.Trim());
                        cmd.Parameters.AddWithValue("@units", c.Units);
                        cmd.Parameters.AddWithValue("@department",
                            string.IsNullOrWhiteSpace(c.Department) ? (object)DBNull.Value : c.Department.Trim());

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            return Convert.ToInt32(cmd.LastInsertedId);
                        }

                        errorMessage = "Failed to insert course.";
                        return null;
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                errorMessage = $"Course code '{c.CourseCode.Trim()}' already exists.";
                return null;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return null;
            }
        }

        public bool Update(Course c, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    const string query = @"
                        UPDATE Courses
                        SET courseCode = @courseCode,
                            courseName = @courseName,
                            description = @description,
                            units = @units,
                            department = @department
                        WHERE courseId = @courseId";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@courseId", c.CourseId);
                        cmd.Parameters.AddWithValue("@courseCode", c.CourseCode.Trim());
                        cmd.Parameters.AddWithValue("@courseName", c.CourseName.Trim());
                        cmd.Parameters.AddWithValue("@description",
                            string.IsNullOrWhiteSpace(c.Description) ? (object)DBNull.Value : c.Description.Trim());
                        cmd.Parameters.AddWithValue("@units", c.Units);
                        cmd.Parameters.AddWithValue("@department",
                            string.IsNullOrWhiteSpace(c.Department) ? (object)DBNull.Value : c.Department.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            errorMessage = "Course record not found.";
                            return false;
                        }

                        return true;
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                errorMessage = $"Course code '{c.CourseCode.Trim()}' already exists.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public DataTable GetAllCourses()
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                const string query = @"
                    SELECT
                        c.courseId,
                        c.courseCode AS 'Course Code',
                        c.courseName AS 'Course Name',
                        c.units AS 'Units',
                        c.department AS 'Department',
                        c.description AS 'Description',
                        COALESCE(u.username, 'N/A') AS 'Created By'
                    FROM Courses c
                    LEFT JOIN users u ON c.createdBy = u.userId
                    ORDER BY c.courseCode ASC";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        /// <summary>
        /// Search sa courses base sa course code, name, department, o description.
        /// Gamit sa Sidebar Search ug sa global SearchResultsControl.
        /// Kung blank ang searchText, mu-balik ang tanang courses (parehas sa GetAllCourses).
        /// </summary>
        public DataTable SearchCourses(string? searchText)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();

                string trimmed = (searchText ?? string.Empty).Trim();

                const string baseQuery = @"
                    SELECT
                        c.courseId,
                        c.courseCode AS 'Course Code',
                        c.courseName AS 'Course Name',
                        c.units AS 'Units',
                        c.department AS 'Department',
                        c.description AS 'Description',
                        COALESCE(u.username, 'N/A') AS 'Created By'
                    FROM Courses c
                    LEFT JOIN users u ON c.createdBy = u.userId";

                string query;
                using (MySqlCommand cmd = new MySqlCommand())
                {
                    cmd.Connection = conn;

                    if (trimmed.Length == 0)
                    {
                        query = baseQuery + " ORDER BY c.courseCode ASC";
                    }
                    else
                    {
                        query = baseQuery + @"
                    WHERE c.courseCode LIKE @searchText
                       OR c.courseName LIKE @searchText
                       OR c.department LIKE @searchText
                       OR c.description LIKE @searchText
                       OR CAST(c.units AS CHAR) LIKE @searchText
                    ORDER BY c.courseCode ASC";
                        cmd.Parameters.AddWithValue("@searchText", $"%{trimmed}%");
                    }

                    cmd.CommandText = query;

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public bool Delete(int courseId, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (courseId <= 0)
            {
                errorMessage = "Invalid course ID.";
                return false;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    const string query = "DELETE FROM Courses WHERE courseId = @courseId";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@courseId", courseId);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            errorMessage = "Course record not found.";
                            return false;
                        }

                        return true;
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                errorMessage = "Cannot delete this course because it is linked to other records.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}