using System;
using System.Configuration;
using System.Data;
using MySqlConnector;
using StudentManagementSystem.Model;

namespace StudentManagementSystem
{
    public class StudentRepository
    {
        private readonly string connString;

        public StudentRepository()
        {
            string baseConn = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            connString = baseConn.Contains("AllowUserVariables", StringComparison.OrdinalIgnoreCase)
                ? baseConn
                : baseConn.TrimEnd(';') + ";AllowUserVariables=True;";
        }

        public bool Exists(string studentId)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                const string query = "SELECT COUNT(*) FROM students WHERE studentId = @studentId";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@studentId", studentId.Trim());
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public bool Insert(Student s)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();

                // Kuhaon ang userId sa naka-login nga Admin o RegistrarStaff
                int? activeUserId = s.RegisteredBy ?? User.CurrentLoggedInUser?.UserId;

                // I-pass sa MySQL session variable para mabasa sa trg_students_before_insert
                using (MySqlCommand sessionCmd = new MySqlCommand("SET @current_user_id = @userId;", conn))
                {
                    sessionCmd.Parameters.AddWithValue("@userId",
                        activeUserId.HasValue ? (object)activeUserId.Value : DBNull.Value);
                    sessionCmd.ExecuteNonQuery();
                }

                // Ang trigger na ang automatic mo-fill sa registeredBy sa database
                const string query = @"
                    INSERT INTO students
                        (studentId, firstName, lastName, birthDate, program, yearLevel, email)
                    VALUES
                        (@studentId, @firstName, @lastName, @birthDate, @program, @yearLevel, @email)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@studentId", s.StudentId.Trim());
                    cmd.Parameters.AddWithValue("@firstName", s.FirstName.Trim());
                    cmd.Parameters.AddWithValue("@lastName", s.LastName.Trim());
                    cmd.Parameters.AddWithValue("@birthDate", s.BirthDate.Date);
                    cmd.Parameters.AddWithValue("@program", s.Program.Trim());
                    cmd.Parameters.AddWithValue("@yearLevel", s.YearLevel);
                    cmd.Parameters.AddWithValue("@email", s.Email.Trim());

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Update(Student s)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                const string query = @"
                    UPDATE students
                    SET firstName = @firstName,
                        lastName = @lastName,
                        birthDate = @birthDate,
                        program = @program,
                        yearLevel = @yearLevel,
                        email = @email
                    WHERE studentId = @studentId";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@studentId", s.StudentId.Trim());
                    cmd.Parameters.AddWithValue("@firstName", s.FirstName.Trim());
                    cmd.Parameters.AddWithValue("@lastName", s.LastName.Trim());
                    cmd.Parameters.AddWithValue("@birthDate", s.BirthDate.Date);
                    cmd.Parameters.AddWithValue("@program", s.Program.Trim());
                    cmd.Parameters.AddWithValue("@yearLevel", s.YearLevel);
                    cmd.Parameters.AddWithValue("@email", s.Email.Trim());

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public DataTable GetAllStudents()
        {
            DataTable table = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                const string query = @"
                    SELECT
                        studentId AS 'Student ID',
                        firstName AS 'First Name',
                        lastName AS 'Last Name',
                        birthDate AS 'Birth Date',
                        program AS 'Program',
                        yearLevel AS 'Year Level',
                        email AS 'Email'
                    FROM students
                    ORDER BY lastName, firstName";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    table.Load(reader);
                }
            }

            return table;
        }

        /// <summary>
        /// Search sa students base sa bisan unsang text (ID, ngalan, program, o email).
        /// Gamit sa Sidebar Search ug sa global SearchResultsControl.
        /// Kung blank ang searchText, mu-balik ang tanang students (parehas sa GetAllStudents).
        /// </summary>
        public DataTable SearchStudents(string? searchText)
        {
            DataTable table = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();

                string trimmed = (searchText ?? string.Empty).Trim();

                const string baseQuery = @"
                    SELECT
                        studentId AS 'Student ID',
                        firstName AS 'First Name',
                        lastName AS 'Last Name',
                        birthDate AS 'Birth Date',
                        program AS 'Program',
                        yearLevel AS 'Year Level',
                        email AS 'Email'
                    FROM students";

                string query;
                using (MySqlCommand cmd = new MySqlCommand())
                {
                    cmd.Connection = conn;

                    if (trimmed.Length == 0)
                    {
                        query = baseQuery + " ORDER BY lastName, firstName";
                    }
                    else
                    {
                        // LIKE filter sa tanang importanteng columns (case-insensitive)
                        query = baseQuery + @"
                    WHERE studentId LIKE @searchText
                       OR firstName LIKE @searchText
                       OR lastName LIKE @searchText
                       OR CONCAT(firstName, ' ', lastName) LIKE @searchText
                       OR program LIKE @searchText
                       OR email LIKE @searchText
                       OR CAST(yearLevel AS CHAR) LIKE @searchText
                    ORDER BY lastName, firstName";
                        cmd.Parameters.AddWithValue("@searchText", $"%{trimmed}%");
                    }

                    cmd.CommandText = query;

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        table.Load(reader);
                    }
                }
            }

            return table;
        }

        public bool Delete(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
                return false;

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                const string query = "DELETE FROM students WHERE studentId = @studentId";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@studentId", studentId.Trim());
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}