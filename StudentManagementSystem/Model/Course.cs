using System;

namespace StudentManagementSystem.Model
{
    public class Course
    {
        private int courseId;
        private string courseCode;
        private string courseName;
        private string? description;
        private int units;
        private string? department;

        public int CourseId
        {
            get => courseId;
            set => courseId = value;
        }

        public string CourseCode
        {
            get => courseCode;
            set => courseCode = value;
        }

        public string CourseName
        {
            get => courseName;
            set => courseName = value;
        }

        public string? Description
        {
            get => description;
            set => description = value;
        }

        public int Units
        {
            get => units;
            set => units = value;
        }

        public string? Department
        {
            get => department;
            set => department = value;
        }

        // userId sa naka-login nga Admin o RegistrarStaff nga nag-add sa course
        public int? CreatedBy { get; set; }

        public Course(int courseId, string courseCode, string courseName,
                      int units, string? department = null, string? description = null)
        {
            this.courseId = courseId;
            this.courseCode = courseCode;
            this.courseName = courseName;
            this.units = units;
            this.department = department;
            this.description = description;
        }

        public Course(string courseCode, string courseName,
                      int units, string? department = null, string? description = null)
            : this(0, courseCode, courseName, units, department, description)
        {
        }

        public bool Validate()
        {
            return Validate(out _);
        }

        public bool Validate(out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(courseCode))
            {
                errorMessage = "Course Code is required.";
                return false;
            }

            if (courseCode.Trim().Length > 20)
            {
                errorMessage = "Course Code must not exceed 20 characters.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(courseName))
            {
                errorMessage = "Course Name is required.";
                return false;
            }

            if (courseName.Trim().Length > 150)
            {
                errorMessage = "Course Name must not exceed 150 characters.";
                return false;
            }

            if (units < 1 || units > 12)
            {
                errorMessage = "Units must be between 1 and 12.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(department) && department.Trim().Length > 100)
            {
                errorMessage = "Department must not exceed 100 characters.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(description) && description.Trim().Length > 255)
            {
                errorMessage = "Description must not exceed 255 characters.";
                return false;
            }

            return true;
        }

        public bool Save(out string errorMessage)
        {
            if (!Validate(out errorMessage))
                return false;

            var repo = new CourseRepository();

            if (courseId > 0 && repo.ExistsById(courseId))
            {
                return repo.Update(this, out errorMessage);
            }

            int? insertedId = repo.Insert(this, out errorMessage);
            if (insertedId.HasValue)
            {
                courseId = insertedId.Value;
                return true;
            }

            return false;
        }

        public bool Delete(out string errorMessage)
        {
            if (courseId <= 0)
            {
                errorMessage = "Invalid course ID.";
                return false;
            }

            var repo = new CourseRepository();
            return repo.Delete(courseId, out errorMessage);
        }
    }
}