using System;
using System.Configuration;
using System.Data;
using MySqlConnector;
using StudentManagementSystem.Model;

namespace StudentManagementSystem
{
    public class EnrollmentRepository
    {
        private readonly string connString;

        public EnrollmentRepository()
        {
            string baseConn = ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' was not found. Check App.config and Secrets.config.");

            connString = baseConn.Contains("AllowUserVariables", StringComparison.OrdinalIgnoreCase)
                ? baseConn
                : baseConn.TrimEnd(';') + ";AllowUserVariables=True;";
        }

        public bool ExistsById(int enrollmentId)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                const string query = "SELECT COUNT(*) FROM Enrollments WHERE enrollmentId = @enrollmentId";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@enrollmentId", enrollmentId);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public DataTable GetStudentsLookup()
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                const string query = @"
                    SELECT
                        studentId,
                        CONCAT(studentId, ' - ', lastName, ', ', firstName) AS displayName
                    FROM Students
                    ORDER BY lastName ASC, firstName ASC";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public DataTable GetCoursesLookup()
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                const string query = @"
                    SELECT
                        courseId,
                        CONCAT(courseCode, ' - ', courseName) AS displayName
                    FROM Courses
                    ORDER BY courseCode ASC";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public int? Insert(Enrollment e, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    int? activeUserId = e.EnrolledBy ?? User.CurrentLoggedInUser?.UserId;

                    using (MySqlCommand sessionCmd = new MySqlCommand("SET @current_user_id = @userId;", conn))
                    {
                        sessionCmd.Parameters.AddWithValue("@userId",
                            activeUserId.HasValue ? (object)activeUserId.Value : DBNull.Value);
                        sessionCmd.ExecuteNonQuery();
                    }

                    const string query = @"
                        INSERT INTO Enrollments
                            (studentId, courseId, schoolYear, semester, status, enrollmentDate)
                        VALUES
                            (@studentId, @courseId, @schoolYear, @semester, @status, @enrollmentDate)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentId", e.StudentId.Trim());
                        cmd.Parameters.AddWithValue("@courseId", e.CourseId);
                        cmd.Parameters.AddWithValue("@schoolYear", e.SchoolYear.Trim());
                        cmd.Parameters.AddWithValue("@semester", e.Semester.Trim());
                        cmd.Parameters.AddWithValue("@status", e.Status.Trim());
                        cmd.Parameters.AddWithValue("@enrollmentDate", e.EnrollmentDate.Date);

                        if (cmd.ExecuteNonQuery() > 0)
                            return Convert.ToInt32(cmd.LastInsertedId);

                        errorMessage = "Failed to insert enrollment.";
                        return null;
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                errorMessage = "This student is already enrolled in that course for the selected school year and semester.";
                return null;
            }
            catch (MySqlException ex) when (ex.Number == 1452)
            {
                errorMessage = "Selected student or course no longer exists in the database.";
                return null;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return null;
            }
        }

        public bool Update(Enrollment e, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    const string query = @"
                        UPDATE Enrollments
                        SET studentId = @studentId,
                            courseId = @courseId,
                            schoolYear = @schoolYear,
                            semester = @semester,
                            status = @status,
                            enrollmentDate = @enrollmentDate
                        WHERE enrollmentId = @enrollmentId";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@enrollmentId", e.EnrollmentId);
                        cmd.Parameters.AddWithValue("@studentId", e.StudentId.Trim());
                        cmd.Parameters.AddWithValue("@courseId", e.CourseId);
                        cmd.Parameters.AddWithValue("@schoolYear", e.SchoolYear.Trim());
                        cmd.Parameters.AddWithValue("@semester", e.Semester.Trim());
                        cmd.Parameters.AddWithValue("@status", e.Status.Trim());
                        cmd.Parameters.AddWithValue("@enrollmentDate", e.EnrollmentDate.Date);

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            errorMessage = "Enrollment record not found.";
                            return false;
                        }

                        return true;
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                errorMessage = "This student is already enrolled in that course for the selected school year and semester.";
                return false;
            }
            catch (MySqlException ex) when (ex.Number == 1452)
            {
                errorMessage = "Selected student or course no longer exists in the database.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public DataTable GetAllEnrollments()
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                const string query = @"
                    SELECT
                        e.enrollmentId,
                        e.studentId AS 'Student ID',
                        CONCAT(s.firstName, ' ', s.lastName) AS 'Student Name',
                        e.courseId,
                        c.courseCode AS 'Course Code',
                        c.courseName AS 'Course Name',
                        c.units AS 'Units',
                        e.schoolYear AS 'School Year',
                        e.semester AS 'Semester',
                        e.status AS 'Status',
                        e.enrollmentDate AS 'Date Enrolled',
                        COALESCE(u.username, 'N/A') AS 'Enrolled By'
                    FROM Enrollments e
                    INNER JOIN Students s ON e.studentId = s.studentId
                    INNER JOIN Courses c ON e.courseId = c.courseId
                    LEFT JOIN users u ON e.enrolledBy = u.userId
                    ORDER BY e.schoolYear DESC, e.semester ASC, s.lastName ASC, c.courseCode ASC";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        /// <summary>
        /// Search sa enrollments base sa student ID, ngalan sa estudyante,
        /// course code/name, school year, semester, o status.
        /// Gamit sa Sidebar Search ug sa global SearchResultsControl.
        /// Kung blank ang searchText, mu-balik ang tanang enrollments (parehas sa GetAllEnrollments).
        /// </summary>
        public DataTable SearchEnrollments(string? searchText)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();

                string trimmed = (searchText ?? string.Empty).Trim();

                const string baseQuery = @"
                    SELECT
                        e.enrollmentId,
                        e.studentId AS 'Student ID',
                        CONCAT(s.firstName, ' ', s.lastName) AS 'Student Name',
                        e.courseId,
                        c.courseCode AS 'Course Code',
                        c.courseName AS 'Course Name',
                        c.units AS 'Units',
                        e.schoolYear AS 'School Year',
                        e.semester AS 'Semester',
                        e.status AS 'Status',
                        e.enrollmentDate AS 'Date Enrolled',
                        COALESCE(u.username, 'N/A') AS 'Enrolled By'
                    FROM Enrollments e
                    INNER JOIN Students s ON e.studentId = s.studentId
                    INNER JOIN Courses c ON e.courseId = c.courseId
                    LEFT JOIN users u ON e.enrolledBy = u.userId";

                string query;
                using (MySqlCommand cmd = new MySqlCommand())
                {
                    cmd.Connection = conn;

                    if (trimmed.Length == 0)
                    {
                        query = baseQuery + " ORDER BY e.schoolYear DESC, e.semester ASC, s.lastName ASC, c.courseCode ASC";
                    }
                    else
                    {
                        query = baseQuery + @"
                    WHERE e.studentId LIKE @searchText
                       OR s.firstName LIKE @searchText
                       OR s.lastName LIKE @searchText
                       OR CONCAT(s.firstName, ' ', s.lastName) LIKE @searchText
                       OR c.courseCode LIKE @searchText
                       OR c.courseName LIKE @searchText
                       OR e.schoolYear LIKE @searchText
                       OR e.semester LIKE @searchText
                       OR e.status LIKE @searchText
                    ORDER BY e.schoolYear DESC, e.semester ASC, s.lastName ASC, c.courseCode ASC";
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

        public bool Delete(int enrollmentId, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (enrollmentId <= 0)
            {
                errorMessage = "Invalid enrollment ID.";
                return false;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    const string query = "DELETE FROM Enrollments WHERE enrollmentId = @enrollmentId";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@enrollmentId", enrollmentId);
                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            errorMessage = "Enrollment record not found.";
                            return false;
                        }

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}