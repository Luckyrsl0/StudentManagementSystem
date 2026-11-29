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
            if (u == null || string.IsNullOrWhiteSpace(u.Username) || string.IsNullOrWhiteSpace(u.PasswordHash))
                return false;

            // TODO: I-insert sa database gamit ang u.Username, u.PasswordHash, ug u.Role
            return true;
        }

        public bool DeleteAccount(int id)
        {
            // Dili tugotan kung invalid ID o kung iyang kaugalingong account ang i-delete
            if (id <= 0 || id == this.UserId)
                return false;

            // TODO: I-delete sa database ang user nga naay userId == id
            return true;
        }

        public override string GetPermissions()
        {
            return "Full Access: Manage Accounts & System";
        }
    }
}