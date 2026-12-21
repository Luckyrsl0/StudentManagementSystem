using System.Data;
using MySqlConnector;
using StudentManagementSystem.Model;
using System.Configuration;

namespace StudentManagementSystem
{
    public class UserRepository
    {
        private readonly string connString;

        public UserRepository()
        {
            connString = ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' was not found. Check App.config and Secrets.config.");
        }

        public User? GetUserByUsername(string username)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string query = @"SELECT u.userId, u.username, u.passwordHash, u.role,
                        a.adminCode, r.employeeNo, r.office
                 FROM users u
                 LEFT JOIN Administrator a ON u.userId = a.userId
                 LEFT JOIN RegistrarStaff r ON u.userId = r.userId
                 WHERE u.username = @username";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int id = reader.GetInt32(0);
                            string uname = reader.GetString(1);
                            string dbPassHash = reader.GetString(2);
                            string userRole = reader.GetString(3);

                            if (userRole == "Admin")
                            {
                                string adminCode = reader.IsDBNull(4) ? "ADM-001" : reader.GetString(4);
                                return new Administrator(id, uname, dbPassHash, adminCode);
                            }

                            if (userRole == "Registrar")
                            {
                                string employeeNo = reader.IsDBNull(5) ? "REG-001" : reader.GetString(5);
                                string office = reader.IsDBNull(6) ? "Registrar Office" : reader.GetString(6);
                                return new RegistrarStaff(id, uname, dbPassHash, employeeNo, office);
                            }

                            return new SystemUser(id, uname, dbPassHash, userRole);
                        }
                    }
                }
            }

            return null;
        }

        // Automatic mo-hash gamit ang BCrypt before i-update sa MySQL
        public bool UpdatePassword(string username, string newPlainPassword)
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPlainPassword);

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string query = "UPDATE users SET passwordHash = @passwordHash WHERE username = @username";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@passwordHash", hashedPassword);
                    cmd.Parameters.AddWithValue("@username", username);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool CreateUser(User user, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (user == null ||
                string.IsNullOrWhiteSpace(user.Username) ||
                string.IsNullOrWhiteSpace(user.PasswordHash) ||
                string.IsNullOrWhiteSpace(user.Role))
            {
                errorMessage = "Username, password, and role are required.";
                return false;
            }

            // Hash only if the password isn't already a BCrypt hash
            string passwordHash = IsBcryptHash(user.PasswordHash)
                ? user.PasswordHash
                : BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                using (MySqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string insertUserQuery = @"INSERT INTO users (username, passwordHash, role)
                                           VALUES (@username, @passwordHash, @role)";

                        int newUserId;
                        using (MySqlCommand userCmd = new MySqlCommand(insertUserQuery, conn, transaction))
                        {
                            userCmd.Parameters.AddWithValue("@username", user.Username.Trim());
                            userCmd.Parameters.AddWithValue("@passwordHash", passwordHash);
                            userCmd.Parameters.AddWithValue("@role", user.Role.Trim());
                            userCmd.ExecuteNonQuery();

                            newUserId = Convert.ToInt32(userCmd.LastInsertedId);
                        }

                        if (user is Administrator admin)
                        {
                            string adminCode = string.IsNullOrWhiteSpace(admin.AdminCode)
                                ? $"ADM-{newUserId:D3}"
                                : admin.AdminCode.Trim();

                            string insertAdminQuery = @"INSERT INTO Administrator (userId, adminCode)
                                                VALUES (@userId, @adminCode)";

                            using (MySqlCommand adminCmd = new MySqlCommand(insertAdminQuery, conn, transaction))
                            {
                                adminCmd.Parameters.AddWithValue("@userId", newUserId);
                                adminCmd.Parameters.AddWithValue("@adminCode", adminCode);
                                adminCmd.ExecuteNonQuery();
                            }
                        }
                        else if (user is RegistrarStaff staff)
                        {
                            string employeeNo = string.IsNullOrWhiteSpace(staff.EmployeeNo)
                                ? $"REG-{newUserId:D3}"
                                : staff.EmployeeNo.Trim();
                            string office = string.IsNullOrWhiteSpace(staff.Office)
                                ? "Registrar Office"
                                : staff.Office.Trim();

                            string insertStaffQuery = @"INSERT INTO RegistrarStaff (userId, employeeNo, office)
                                                VALUES (@userId, @employeeNo, @office)";

                            using (MySqlCommand staffCmd = new MySqlCommand(insertStaffQuery, conn, transaction))
                            {
                                staffCmd.Parameters.AddWithValue("@userId", newUserId);
                                staffCmd.Parameters.AddWithValue("@employeeNo", employeeNo);
                                staffCmd.Parameters.AddWithValue("@office", office);
                                staffCmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (MySqlException ex) when (ex.Number == 1062)
                    {
                        transaction.Rollback();
                        errorMessage = "Username, admin code, or employee number already exists.";
                        return false;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        errorMessage = ex.Message;
                        return false;
                    }
                }
            }
        }

        public DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string query = @"SELECT 
                            u.userId AS 'User ID',
                            u.username AS 'Username',
                            u.role AS 'Role',
                            COALESCE(a.adminCode, r.employeeNo, 'N/A') AS 'Code / Employee No',
                            COALESCE(r.office, 'N/A') AS 'Office'
                         FROM users u
                         LEFT JOIN Administrator a ON u.userId = a.userId
                         LEFT JOIN RegistrarStaff r ON u.userId = r.userId
                         ORDER BY u.userId ASC";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        /// <summary>
        /// Search sa user accounts base sa username, role, admin code,
        /// employee number, o office. Para sa Sidebar Search sa AdministratorControl.
        /// Admin lang ang gusto makita sa results, mao nga i-check sa caller ang role.
        /// Kung blank ang searchText, mu-balik ang tanang users (parehas sa GetAllUsers).
        /// </summary>
        public DataTable SearchUsers(string? searchText)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();

                string trimmed = (searchText ?? string.Empty).Trim();

                const string baseQuery = @"
                    SELECT
                        u.userId AS 'User ID',
                        u.username AS 'Username',
                        u.role AS 'Role',
                        COALESCE(a.adminCode, r.employeeNo, 'N/A') AS 'Code / Employee No',
                        COALESCE(r.office, 'N/A') AS 'Office'
                    FROM users u
                    LEFT JOIN Administrator a ON u.userId = a.userId
                    LEFT JOIN RegistrarStaff r ON u.userId = r.userId";

                string query;
                using (MySqlCommand cmd = new MySqlCommand())
                {
                    cmd.Connection = conn;

                    if (trimmed.Length == 0)
                    {
                        query = baseQuery + " ORDER BY u.userId ASC";
                    }
                    else
                    {
                        query = baseQuery + @"
                    WHERE u.username LIKE @searchText
                       OR u.role LIKE @searchText
                       OR a.adminCode LIKE @searchText
                       OR r.employeeNo LIKE @searchText
                       OR r.office LIKE @searchText
                    ORDER BY u.userId ASC";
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

        public bool DeleteUser(int userId, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (userId <= 0)
            {
                errorMessage = "Invalid user ID.";
                return false;
            }

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string query = "DELETE FROM users WHERE userId = @userId";

                try
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            errorMessage = "User account not found.";
                            return false;
                        }

                        return true;
                    }
                }
                catch (Exception ex)
                {
                    errorMessage = ex.Message;
                    return false;
                }
            }
        }

        private static bool IsBcryptHash(string value)
        {
            return value.Length == 60 &&
                   (value.StartsWith("$2a$") || value.StartsWith("$2b$") || value.StartsWith("$2y$"));
        }
    }
}