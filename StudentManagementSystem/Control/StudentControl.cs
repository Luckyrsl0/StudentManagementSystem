using MySqlConnector;
using StudentManagementSystem.Model;
using System;
using System.Data;
using System.Windows.Forms;

namespace StudentManagementSystem.Control
{
    public partial class StudentControl : UserControl, ISearchableControl
    {
        // Ang gi-search nga text gikan sa sidebar (null kung wala pa)
        private string? activeSearchText;

        public StudentControl()
        {
            InitializeComponent();
            Load += StudentControl_Load;
        }

        private void StudentControl_Load(object? sender, EventArgs e)
        {
            if (!DesignMode)
            {
                LoadStudents();
            }
        }

        public void LoadStudents()
        {
            try
            {
                var repo = new StudentRepository();
                dataGridView1.DataSource = repo.GetAllStudents();

                // Kung naay active nga search gikan sa sidebar, i-apply dayon
                if (!string.IsNullOrWhiteSpace(activeSearchText) &&
                    dataGridView1.DataSource is DataTable table)
                {
                    SearchFilterHelper.ApplyRowFilter(table, activeSearchText);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to load student records: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== Sidebar Search support =====

        /// <summary>
        /// Tawagon sa MainForm kung mag-type ang user sa sidebar search box.
        /// Naka-live filter ni sa DataTable so dili na kinahanglan mag-query sa DB.
        /// </summary>
        public void ApplySearch(string searchText)
        {
            activeSearchText = searchText;

            if (dataGridView1.DataSource is not DataTable table)
                return;

            SearchFilterHelper.ApplyRowFilter(table, searchText);
        }

        /// <summary>
        /// Tawagon sa MainForm kung manglimpyo na ang sidebar search box.
        /// </summary>
        public void ClearSearch()
        {
            activeSearchText = null;

            if (dataGridView1.DataSource is not DataTable table)
                return;

            SearchFilterHelper.ApplyRowFilter(table, null);
        }

        public void EditSelectedStudent(object? sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a student to edit.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dataGridView1.CurrentRow;
            string? studentId = row.Cells["Student ID"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(studentId))
                return;

            string firstName = row.Cells["First Name"].Value?.ToString() ?? string.Empty;
            string lastName = row.Cells["Last Name"].Value?.ToString() ?? string.Empty;
            string program = row.Cells["Program"].Value?.ToString() ?? string.Empty;
            string email = row.Cells["Email"].Value?.ToString() ?? string.Empty;

            DateTime birthDate = row.Cells["Birth Date"].Value is DateTime dt
                ? dt
                : DateTime.TryParse(row.Cells["Birth Date"].Value?.ToString(), out DateTime parsedDate)
                    ? parsedDate
                    : DateTime.Today.AddYears(-18);

            int yearLevel = row.Cells["Year Level"].Value is int yl
                ? yl
                : int.TryParse(row.Cells["Year Level"].Value?.ToString(), out int parsedYear)
                    ? parsedYear
                    : 1;
            yearLevel = Math.Max(1, Math.Min(6, yearLevel));

            var student = new Student(studentId, firstName, lastName, birthDate, program, yearLevel, email);

            if (!EditStudentControl.ShowEditDialog(student, FindForm()))
                return;

            try
            {
                var repo = new StudentRepository();
                if (repo.Update(student))
                {
                    MessageBox.Show("Student record updated successfully.",
                        "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStudents();
                }
                else
                {
                    MessageBox.Show("Student record not found or could not be updated.",
                        "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("That email address is already used by another student.",
                    "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void DeleteSelectedStudent(object? sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a student to delete.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? studentId = dataGridView1.CurrentRow.Cells["Student ID"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(studentId))
                return;

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete Student ID '{studentId}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                var repo = new StudentRepository();
                if (repo.Delete(studentId))
                {
                    MessageBox.Show("Student record deleted successfully.",
                        "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStudents();
                }
                else
                {
                    MessageBox.Show("Student record not found or could not be deleted.",
                        "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("Cannot delete this student because they have existing enrollment records.",
                    "Delete Restricted", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}