using System;
using System.Text.RegularExpressions;

namespace StudentManagementSystem.Model
{
    public class Enrollment
    {
        private int enrollmentId;
        private string studentId;
        private int courseId;
        private string schoolYear;
        private string semester;
        private string status;
        private DateTime enrollmentDate;

        public int EnrollmentId
        {
            get => enrollmentId;
            set => enrollmentId = value;
        }

        public string StudentId
        {
            get => studentId;
            set => studentId = value;
        }

        public int CourseId
        {
            get => courseId;
            set => courseId = value;
        }

        public string SchoolYear
        {
            get => schoolYear;
            set => schoolYear = value;
        }

        public string Semester
        {
            get => semester;
            set => semester = value;
        }

        public string Status
        {
            get => status;
            set => status = value;
        }

        public DateTime EnrollmentDate
        {
            get => enrollmentDate;
            set => enrollmentDate = value;
        }

        public int? EnrolledBy { get; set; }

        public Enrollment(int enrollmentId, string studentId, int courseId,
                          string schoolYear, string semester, string status,
                          DateTime enrollmentDate)
        {
            this.enrollmentId = enrollmentId;
            this.studentId = studentId;
            this.courseId = courseId;
            this.schoolYear = schoolYear;
            this.semester = semester;
            this.status = status;
            this.enrollmentDate = enrollmentDate;
        }

        public Enrollment(string studentId, int courseId, string schoolYear,
                          string semester, string status, DateTime enrollmentDate)
            : this(0, studentId, courseId, schoolYear, semester, status, enrollmentDate)
        {
        }

        public bool Validate()
        {
            return Validate(out _);
        }

        public bool Validate(out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(studentId))
            {
                errorMessage = "Please select a student.";
                return false;
            }

            if (studentId.Trim().Length > 20)
            {
                errorMessage = "Student ID must not exceed 20 characters.";
                return false;
            }

            if (courseId <= 0)
            {
                errorMessage = "Please select a course.";
                return false;
            }

            string trimmedSy = schoolYear?.Trim() ?? string.Empty;
            if (!Regex.IsMatch(trimmedSy, @"^\d{4}-\d{4}$"))
            {
                errorMessage = "School Year must follow the format YYYY-YYYY (e.g., 2026-2027).";
                return false;
            }

            string[] years = trimmedSy.Split('-');
            if (!int.TryParse(years[0], out int startYear) ||
                !int.TryParse(years[1], out int endYear) ||
                endYear != startYear + 1)
            {
                errorMessage = "School Year must be consecutive years (e.g., 2026-2027).";
                return false;
            }

            string trimmedSem = semester?.Trim() ?? string.Empty;
            if (trimmedSem != "1st Semester" && trimmedSem != "2nd Semester" && trimmedSem != "Summer")
            {
                errorMessage = "Please select a valid semester.";
                return false;
            }

            string trimmedStatus = status?.Trim() ?? string.Empty;
            if (trimmedStatus != "Enrolled" && trimmedStatus != "Completed" && trimmedStatus != "Dropped")
            {
                errorMessage = "Please select a valid status.";
                return false;
            }

            if (enrollmentDate.Date > DateTime.Today)
            {
                errorMessage = "Enrollment Date cannot be in the future.";
                return false;
            }

            return true;
        }

        public bool Save(out string errorMessage)
        {
            if (!Validate(out errorMessage))
                return false;

            var repo = new EnrollmentRepository();

            if (enrollmentId > 0 && repo.ExistsById(enrollmentId))
                return repo.Update(this, out errorMessage);

            int? insertedId = repo.Insert(this, out errorMessage);
            if (insertedId.HasValue)
            {
                enrollmentId = insertedId.Value;
                return true;
            }

            return false;
        }

        public bool Delete(out string errorMessage)
        {
            if (enrollmentId <= 0)
            {
                errorMessage = "Invalid enrollment ID.";
                return false;
            }

            var repo = new EnrollmentRepository();
            return repo.Delete(enrollmentId, out errorMessage);
        }
    }
}