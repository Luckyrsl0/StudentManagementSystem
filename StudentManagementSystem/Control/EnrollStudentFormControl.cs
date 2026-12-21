using System;
using System.Data;
using System.Windows.Forms;
using StudentManagementSystem.Model;

namespace StudentManagementSystem.Control
{
    public partial class EnrollStudentFormControl : UserControl
    {
        private int editingEnrollmentId;

        public event EventHandler? EnrollmentSaved;
        public event EventHandler? Cancelled;

        public bool IsEditMode => editingEnrollmentId > 0;

        public EnrollStudentFormControl()
        {
            InitializeComponent();
        }

        public void LoadForAdd(DataTable studentsLookup, DataTable coursesLookup)
        {
            editingEnrollmentId = 0;
            lblFormTitle.Text = "Enroll Student";
            btnSaveEnrollment.Text = "Enroll";

            BindLookups(studentsLookup, coursesLookup);

            if (cmbStudent.Items.Count > 0) cmbStudent.SelectedIndex = 0;
            if (cmbCourse.Items.Count > 0) cmbCourse.SelectedIndex = 0;

            txtSchoolYear.Text = GetDefaultSchoolYear();
            cmbSemester.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            dtpEnrollmentDate.Value = DateTime.Today;

            cmbStudent.Focus();
        }

        public void LoadForEdit(DataTable studentsLookup, DataTable coursesLookup, Enrollment existing)
        {
            editingEnrollmentId = existing.EnrollmentId;
            lblFormTitle.Text = "Edit Enrollment";
            btnSaveEnrollment.Text = "Save Changes";

            BindLookups(studentsLookup, coursesLookup);

            if (!string.IsNullOrWhiteSpace(existing.StudentId))
                cmbStudent.SelectedValue = existing.StudentId;

            if (existing.CourseId > 0)
                cmbCourse.SelectedValue = existing.CourseId;

            txtSchoolYear.Text = existing.SchoolYear;
            cmbSemester.SelectedItem = cmbSemester.Items.Contains(existing.Semester) ? existing.Semester : "1st Semester";
            cmbStatus.SelectedItem = cmbStatus.Items.Contains(existing.Status) ? existing.Status : "Enrolled";

            if (existing.EnrollmentDate >= dtpEnrollmentDate.MinDate && existing.EnrollmentDate <= dtpEnrollmentDate.MaxDate)
                dtpEnrollmentDate.Value = existing.EnrollmentDate;

            cmbStatus.Focus();
        }

        private void BindLookups(DataTable studentsLookup, DataTable coursesLookup)
        {
            cmbStudent.DataSource = null;
            cmbStudent.DisplayMember = "displayName";
            cmbStudent.ValueMember = "studentId";
            cmbStudent.DataSource = studentsLookup;

            cmbCourse.DataSource = null;
            cmbCourse.DisplayMember = "displayName";
            cmbCourse.ValueMember = "courseId";
            cmbCourse.DataSource = coursesLookup;
        }

        private static string GetDefaultSchoolYear()
        {
            int startYear = DateTime.Today.Month >= 6 ? DateTime.Today.Year : DateTime.Today.Year - 1;
            return $"{startYear}-{startYear + 1}";
        }

        private void btnSaveEnrollment_Click(object? sender, EventArgs e)
        {
            string studentId = (cmbStudent.SelectedValue != null && cmbStudent.SelectedValue != DBNull.Value)
                ? Convert.ToString(cmbStudent.SelectedValue)!.Trim()
                : string.Empty;

            int courseId = (cmbCourse.SelectedValue != null && cmbCourse.SelectedValue != DBNull.Value)
                ? Convert.ToInt32(cmbCourse.SelectedValue)
                : 0;

            Enrollment enrollment = new Enrollment(
                editingEnrollmentId,
                studentId,
                courseId,
                txtSchoolYear.Text.Trim(),
                cmbSemester.SelectedItem?.ToString() ?? string.Empty,
                cmbStatus.SelectedItem?.ToString() ?? string.Empty,
                dtpEnrollmentDate.Value.Date)
            {
                EnrolledBy = User.CurrentLoggedInUser?.UserId
            };

            if (!enrollment.Save(out string errorMessage))
            {
                MessageBox.Show(errorMessage,
                    "Save Enrollment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EnrollmentSaved?.Invoke(this, EventArgs.Empty);
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            Cancelled?.Invoke(this, EventArgs.Empty);
        }
    }
}