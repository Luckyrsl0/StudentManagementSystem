using System;

namespace StudentManagementSystem.Model
{
    public class Administrator : User
    {
        private string adminCode;

        public string AdminCode
        {
            get => adminCode;
            set => adminCode = value;
        }

        public Administrator(int userId, string username, string passwordHash, string adminCode)
            : base(userId, username, passwordHash, "Admin")
        {
            this.adminCode = adminCode;
        }

        public bool CreateAccount(User u)
        {
            return CreateAccount(u, out _);
        }

        public bool CreateAccount(User u, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (u == null ||
                string.IsNullOrWhiteSpace(u.Username) ||
                string.IsNullOrWhiteSpace(u.PasswordHash) ||
                string.IsNullOrWhiteSpace(u.Role))
            {
                errorMessage = "Please fill in all required fields.";
                return false;
            }

            var repository = new UserRepository();
            return repository.CreateUser(u, out errorMessage);
        }

        public bool DeleteAccount(int id)
        {
            return DeleteAccount(id, out _);
        }

        public bool DeleteAccount(int id, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (id <= 0)
            {
                errorMessage = "Invalid user ID.";
                return false;
            }
            
            if (id == this.UserId)
            {
                errorMessage = "You cannot delete your own account.";
                return false;
            }

            var repository = new UserRepository();
            return repository.DeleteUser(id, out errorMessage);
        }

        public override string GetPermissions()
        {
            return "Full Access: Manage Accounts & System";
        }
    }
}