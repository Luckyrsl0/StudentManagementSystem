using System;

namespace StudentManagementSystem.Model
{
    public class RegistrarStaff : User
    {
        private string employeeNo;
        private string office;

        public string EmployeeNo
        {
            get => employeeNo;
            set => employeeNo = value;
        }

        public string Office
        {
            get => office;
            set => office = value;
        }

        public RegistrarStaff(int userId, string username, string passwordHash, string employeeNo, string office)
            : base(userId, username, passwordHash, "Registrar")
        {
            this.employeeNo = employeeNo;
            this.office = office;
        }

        public bool RegisterStudent(Student s)
        {
            if (s == null || !s.Validate())
                return false;

            s.RegisteredBy = this.UserId;
            return s.Save();
        }

        public bool UpdateStudent(Student s)
        {
            if (s == null || !s.Validate())
                return false;

            // TODO: I-update sa database ang student nga naay studentId == s.StudentId
            return s.Save();
        }

        public override string GetPermissions()
        {
            return "Limited Access: Register & Update Students";
        }
    }
}