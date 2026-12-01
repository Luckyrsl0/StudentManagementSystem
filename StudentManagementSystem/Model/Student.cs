using System;
using System.Net.Mail;

namespace StudentManagementSystem.Model
{
    public class Student
    {
        private string studentId;
        private string firstName;
        private string lastName;
        private DateTime birthDate;
        private string program;
        private int yearLevel;
        private string email;

        public string StudentId
        {
            get => studentId;
            set => studentId = value;
        }

        public string FirstName
        {
            get => firstName;
            set => firstName = value;
        }

        public string LastName
        {
            get => lastName;
            set => lastName = value;
        }

        public DateTime BirthDate
        {
            get => birthDate;
            set => birthDate = value;
        }

        public string Program
        {
            get => program;
            set => program = value;
        }

        public int YearLevel
        {
            get => yearLevel;
            set => yearLevel = value;
        }

        public string Email
        {
            get => email;
            set => email = value;
        }

        // userId sa RegistrarStaff nga nag-register (null kung wala pa o na-delete na ang account)
        public int? RegisteredBy { get; set; }

        public Student(string studentId, string firstName, string lastName,
                       DateTime birthDate, string program, int yearLevel, string email)
        {
            this.studentId = studentId;
            this.firstName = firstName;
            this.lastName = lastName;
            this.birthDate = birthDate;
            this.program = program;
            this.yearLevel = yearLevel;
            this.email = email;
        }

        public bool Validate()
        {
            if (string.IsNullOrWhiteSpace(studentId) ||
                string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(program) ||
                string.IsNullOrWhiteSpace(email))
                return false;

            // Dili pwede ang birthDate sa future
            if (birthDate.Date >= DateTime.Today)
                return false;

            // Parehas sa CHECK constraint sa database (1 hangtod 6)
            if (yearLevel < 1 || yearLevel > 6)
                return false;

            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email.Trim();
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public string GetFullName()
        {
            return $"{firstName} {lastName}".Trim();
        }

        public bool Save()
        {
            if (!Validate())
                return false;

            var repo = new StudentRepository();
            return repo.Exists(studentId) ? repo.Update(this) : repo.Insert(this);
        }

        public bool Delete()
        {
            if (string.IsNullOrWhiteSpace(studentId))
                return false;

            // TODO: I-delete sa database ang student nga naay studentId == this.studentId
            // Mapakyas kung naay Enrollment records (ON DELETE RESTRICT)
            return true;
        }
    }
}