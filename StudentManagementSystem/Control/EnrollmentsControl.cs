using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using StudentManagementSystem.Model;

namespace StudentManagementSystem.Control
{
    public partial class EnrollmentsControl : UserControl, ISearchableControl
    {
        private readonly EnrollmentRepository enrollmentRepository = new EnrollmentRepository();
        private EnrollStudentFormControl? enrollFormControl;
        // Ang gi-search nga text gikan sa sidebar (null kung wala pa)
        private string? activeSearchText;

        public EnrollmentsControl()
        {
            InitializeComponent();
        }

        private void EnrollmentsControl_Load(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
                return;

            RefreshData();
        }

        public void RefreshData()
        {
            HideEnrollmentForm();

            try
            {
                DataTable dt = enrollmentRepository.GetAllEnrollments();
                dgvEnrollments.DataSource = dt;
                ConfigureGridColumns();

                // Kung naay active nga search gikan sa sidebar, i-apply dayon
                if (!string.IsNullOrWhiteSpace(activeSearchText))
                {
                    SearchFilterHelper.ApplyRowFilter(dt, activeSearchText);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load enrollments:\n{ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        /// <summary>
        /// Tawagon sa MainForm kung mag-type ang user sa sidebar search box.
        /// Naka-live filter ni sa DataTable so dili na kinahanglan mag-query sa DB.
        /// </summary>
        public void ApplySearch(string searchText)
        {
            activeSearchText = searchText;

            // Kung abli gihapon ang enroll form, dili na dapat mag-filter
            if (enrollFormControl != null && enrollFormControl.Visible)
                return;

            if (dgvEnrollments.DataSource is not DataTable table)
                return;

            SearchFilterHelper.ApplyRowFilter(table, searchText);
        }

        /// <summary>
        /// Tawagon sa MainForm kung manglimpyo na ang sidebar search box.
        /// </summary>
        public void ClearSearch()
        {
            activeSearchText = null;

            if (dgvEnrollments.DataSource is not DataTable table)
                return;

            SearchFilterHelper.ApplyRowFilter(table, null);
        }

        private EnrollStudentFormControl EnsureFormControl()
        {
            if (enrollFormControl == null)
            {
                enrollFormControl = new EnrollStudentFormControl
                {
                    Dock = DockStyle.Fill,
                    Visible = false
                };
                enrollFormControl.EnrollmentSaved += EnrollFormControl_EnrollmentSaved;
                enrollFormControl.Cancelled += EnrollFormControl_Cancelled;
                Controls.Add(enrollFormControl);
            }

            return enrollFormControl;
        }

        private EnrollStudentFormControl ShowEnrollmentForm()
        {
            SuspendLayout();

            pnlHeader.Visible = false;
            pnlBody.Visible = false;
            pnlFooter.Visible = false;

            EnrollStudentFormControl form = EnsureFormControl();
            form.Visible = true;
            form.BringToFront();

            ResumeLayout(true);
            return form;
        }

        private void HideEnrollmentForm()
        {
            SuspendLayout();

            if (enrollFormControl != null)
            {
                enrollFormControl.Visible = false;
                enrollFormControl.SendToBack();
            }

            pnlHeader.Visible = true;
            pnlBody.Visible = true;
            pnlFooter.Visible = true;

            ResumeLayout(true);

            // Kung naay active nga search gikan sa sidebar, i-apply dayon
            // sa enrollment list kay naka-balik na ang grid view.
            if (!string.IsNullOrWhiteSpace(activeSearchText) &&
                dgvEnrollments.DataSource is DataTable table)
            {
                SearchFilterHelper.ApplyRowFilter(table, activeSearchText);
            }
        }

        private void EnrollFormControl_EnrollmentSaved(object? sender, EventArgs e)
        {
            bool wasEdit = enrollFormControl?.IsEditMode ?? false;
            RefreshData();
            MessageBox.Show(
                wasEdit ? "Enrollment updated successfully!" : "Student enrolled successfully!",
                wasEdit ? "Updated" : "Enrolled",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void EnrollFormControl_Cancelled(object? sender, EventArgs e)
        {
            HideEnrollmentForm();
        }

        private void ConfigureGridColumns()
        {
            if (dgvEnrollments.Columns.Contains("enrollmentId"))
                dgvEnrollments.Columns["enrollmentId"]!.Visible = false;

            if (dgvEnrollments.Columns.Contains("courseId"))
                dgvEnrollments.Columns["courseId"]!.Visible = false;

            SetColumnSizing("Student ID", 85, 85);
            SetColumnSizing("Student Name", 130, 125);
            SetColumnSizing("Course Code", 85, 80);
            SetColumnSizing("Course Name", 145, 130);
            SetColumnSizing("Units", 55, 50);
            SetColumnSizing("School Year", 90, 85);
            SetColumnSizing("Semester", 95, 90);
            SetColumnSizing("Status", 80, 75);
            SetColumnSizing("Date Enrolled", 100, 95);
            SetColumnSizing("Enrolled By", 90, 80);

            if (dgvEnrollments.Columns.Contains("Date Enrolled"))
                dgvEnrollments.Columns["Date Enrolled"]!.DefaultCellStyle.Format = "yyyy-MM-dd";
        }

        private void SetColumnSizing(string columnName, float fillWeight, int minWidth)
        {
            if (!dgvEnrollments.Columns.Contains(columnName)) return;
            dgvEnrollments.Columns[columnName]!.FillWeight = fillWeight;
            dgvEnrollments.Columns[columnName]!.MinimumWidth = minWidth;
        }

        private void btnEnrollStudent_Click(object? sender, EventArgs e)
        {
            if (!TryLoadLookups(out DataTable studentsDt, out DataTable coursesDt))
                return;

            EnrollStudentFormControl form = ShowEnrollmentForm();
            form.LoadForAdd(studentsDt, coursesDt);
        }

        // Double-click sa bisan unsang row para ma-edit
        private void dgvEnrollments_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvEnrollments.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            object? idObj = row.Cells["enrollmentId"].Value;
            if (idObj == null || idObj == DBNull.Value) return;

            int courseId = row.Cells["courseId"].Value != null && row.Cells["courseId"].Value != DBNull.Value
                ? Convert.ToInt32(row.Cells["courseId"].Value)
                : 0;

            DateTime dateEnrolled = row.Cells["Date Enrolled"].Value != null && row.Cells["Date Enrolled"].Value != DBNull.Value
                ? Convert.ToDateTime(row.Cells["Date Enrolled"].Value)
                : DateTime.Today;

            Enrollment existing = new Enrollment(
                Convert.ToInt32(idObj),
                Convert.ToString(row.Cells["Student ID"].Value) ?? string.Empty,
                courseId,
                Convert.ToString(row.Cells["School Year"].Value) ?? string.Empty,
                Convert.ToString(row.Cells["Semester"].Value) ?? "1st Semester",
                Convert.ToString(row.Cells["Status"].Value) ?? "Enrolled",
                dateEnrolled);

            if (!TryLoadLookups(out DataTable studentsDt, out DataTable coursesDt))
                return;

            EnrollStudentFormControl form = ShowEnrollmentForm();
            form.LoadForEdit(studentsDt, coursesDt, existing);
        }

        private bool TryLoadLookups(out DataTable studentsDt, out DataTable coursesDt)
        {
            studentsDt = new DataTable();
            coursesDt = new DataTable();

            try
            {
                studentsDt = enrollmentRepository.GetStudentsLookup();
                coursesDt = enrollmentRepository.GetCoursesLookup();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load students and courses:\n{ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (studentsDt.Rows.Count == 0 || coursesDt.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one Student and one Course before enrolling.",
                    "Missing Records", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnRemoveEnrollment_Click(object? sender, EventArgs e)
        {
            if (dgvEnrollments.CurrentRow == null || dgvEnrollments.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select an enrollment record to remove.",
                    "Remove Enrollment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvEnrollments.CurrentRow;
            object? idObj = row.Cells["enrollmentId"].Value;
            if (idObj == null || idObj == DBNull.Value) return;

            int enrollmentId = Convert.ToInt32(idObj);
            string studentName = Convert.ToString(row.Cells["Student Name"].Value) ?? "this student";
            string courseCode = Convert.ToString(row.Cells["Course Code"].Value) ?? "this course";

            DialogResult confirm = MessageBox.Show(
                $"Remove enrollment of '{studentName}' in '{courseCode}'?",
                "Confirm Remove",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            if (!enrollmentRepository.Delete(enrollmentId, out string errorMessage))
            {
                MessageBox.Show($"Failed to remove enrollment:\n{errorMessage}",
                    "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            RefreshData();
            MessageBox.Show("Enrollment removed successfully.",
                "Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}