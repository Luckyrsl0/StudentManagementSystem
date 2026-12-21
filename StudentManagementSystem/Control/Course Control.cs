using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using StudentManagementSystem.Model;

namespace StudentManagementSystem.Control
{
    public partial class Course_Control : UserControl, ISearchableControl
    {
        private readonly CourseRepository courseRepository = new CourseRepository();
        private DataTable? courseTable;
        // Ang gi-search nga text gikan sa sidebar (null kung wala pa)
        private string? activeSearchText;

        public Course_Control()
        {
            InitializeComponent();
        }

        private void Course_Control_Load(object? sender, EventArgs e)
        {
            // Para dili mag-error ang Visual Studio WinForms Designer pag-abli sa control
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
                return;

            LoadCourses();
        }

        public void LoadCourses()
        {
            try
            {
                courseTable = courseRepository.GetAllCourses();

                // I-set nga pwede ma-edit sa memory ang grid columns before i-save
                string[] editableCols = { "Course Code", "Course Name", "Units", "Department", "Description" };
                foreach (string colName in editableCols)
                {
                    if (courseTable.Columns.Contains(colName))
                    {
                        courseTable.Columns[colName]!.ReadOnly = false;
                        courseTable.Columns[colName]!.AllowDBNull = true;
                    }
                }

                if (courseTable.Columns.Contains("courseId"))
                {
                    courseTable.Columns["courseId"]!.AllowDBNull = true;
                    courseTable.Columns["courseId"]!.ReadOnly = true;
                }

                if (courseTable.Columns.Contains("Created By"))
                {
                    courseTable.Columns["Created By"]!.AllowDBNull = true;
                    courseTable.Columns["Created By"]!.ReadOnly = true;
                }

                dgvCourses.DataSource = courseTable;
                ConfigureGridColumns();
                SetEditMode(false);

                // Kung naay active nga search gikan sa sidebar, i-apply dayon
                // aron magpadayon ang filter bisan paghuman sa save/reload
                if (!string.IsNullOrWhiteSpace(activeSearchText))
                {
                    SearchFilterHelper.ApplyRowFilter(courseTable, activeSearchText);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load courses:\n{ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /// <summary>
        /// Tawagon sa MainForm kung mag-type ang user sa sidebar search box.
        /// Naka-live filter ni sa DataTable. Kung naka-edit mode, i-suspend
        /// una ang filter aron makita tanan ang gi-edit ug bag-ong rows.
        /// </summary>
        public void ApplySearch(string searchText)
        {
            activeSearchText = searchText;

            if (courseTable == null)
                return;

            // Edit mode pa - i-apply dayon ang filter kung mahuman na ang edit
            if (btnSaveCourses.Enabled)
                return;

            SearchFilterHelper.ApplyRowFilter(courseTable, searchText);
        }

        /// <summary>
        /// Tawagon sa MainForm kung manglimpyo na ang sidebar search box.
        /// </summary>
        public void ClearSearch()
        {
            activeSearchText = null;

            if (courseTable == null)
                return;

            if (btnSaveCourses.Enabled)
                return; // Naka-edit mode pa - way filter nga naa pa

            SearchFilterHelper.ApplyRowFilter(courseTable, null);
        }

        private void ConfigureGridColumns()
        {
            if (dgvCourses.Columns.Contains("courseId"))
            {
                dgvCourses.Columns["courseId"]!.Visible = false;
                dgvCourses.Columns["courseId"]!.ReadOnly = true;
            }

            if (dgvCourses.Columns.Contains("Course Code"))
                dgvCourses.Columns["Course Code"]!.FillWeight = 80;

            if (dgvCourses.Columns.Contains("Course Name"))
                dgvCourses.Columns["Course Name"]!.FillWeight = 160;

            if (dgvCourses.Columns.Contains("Units"))
                dgvCourses.Columns["Units"]!.FillWeight = 45;

            if (dgvCourses.Columns.Contains("Department"))
                dgvCourses.Columns["Department"]!.FillWeight = 95;

            if (dgvCourses.Columns.Contains("Description"))
                dgvCourses.Columns["Description"]!.FillWeight = 140;

            if (dgvCourses.Columns.Contains("Created By"))
            {
                dgvCourses.Columns["Created By"]!.FillWeight = 80;
                dgvCourses.Columns["Created By"]!.ReadOnly = true;
            }
        }

        private void SetEditMode(bool editing)
        {
            // Sa WinForms, ang pag-set sa DataGridView.ReadOnly mo-reset sa column ReadOnly flags
            dgvCourses.ReadOnly = !editing;

            if (dgvCourses.Columns.Contains("courseId"))
            {
                dgvCourses.Columns["courseId"]!.Visible = false;
                dgvCourses.Columns["courseId"]!.ReadOnly = true;
            }

            if (dgvCourses.Columns.Contains("Created By"))
            {
                dgvCourses.Columns["Created By"]!.ReadOnly = true;
            }

            btnSaveCourses.Enabled = editing;

            // Edit mode: i-clear una ang filter aron makita ang bag-ong row
            // Human sa edit mode: i-apply dayon ang active nga sidebar search.
            if (editing)
            {
                if (courseTable != null)
                    SearchFilterHelper.ApplyRowFilter(courseTable, null);
            }
            else if (courseTable != null && !string.IsNullOrWhiteSpace(activeSearchText))
            {
                SearchFilterHelper.ApplyRowFilter(courseTable, activeSearchText);
            }
        }

        private bool HasUnsavedChanges()
        {
            if (courseTable == null) return false;

            DataRow[] changed = courseTable.Select(
                "", "", DataViewRowState.Added | DataViewRowState.ModifiedCurrent | DataViewRowState.Deleted);
            return changed.Length > 0;
        }

        // + Add Course
        private void btnAddCourse_Click(object? sender, EventArgs e)
        {
            if (courseTable == null)
            {
                LoadCourses();
                if (courseTable == null) return;
            }

            dgvCourses.EndEdit();
            BindingContext?[courseTable]?.EndCurrentEdit();

            DataRow newRow = courseTable.NewRow();
            newRow["Course Code"] = string.Empty;
            newRow["Course Name"] = string.Empty;
            newRow["Units"] = 3;
            newRow["Department"] = string.Empty;
            newRow["Description"] = string.Empty;

            if (courseTable.Columns.Contains("Created By"))
            {
                courseTable.Columns["Created By"]!.ReadOnly = false;
                newRow["Created By"] = User.CurrentLoggedInUser?.Username ?? "N/A";
                courseTable.Columns["Created By"]!.ReadOnly = true;
            }

            courseTable.Rows.Add(newRow);
            SetEditMode(true);

            // Pangitaon ug i-focus ang bag-ong row (safe bisan naka-sort ang grid)
            foreach (DataGridViewRow gridRow in dgvCourses.Rows)
            {
                if (gridRow.DataBoundItem is DataRowView drv && drv.Row == newRow)
                {
                    dgvCourses.ClearSelection();
                    dgvCourses.CurrentCell = gridRow.Cells["Course Code"];
                    gridRow.Selected = true;
                    dgvCourses.BeginEdit(true);
                    break;
                }
            }
        }

        // Edit
        private void btnEditCourse_Click(object? sender, EventArgs e)
        {
            if (courseTable == null) return;

            if (dgvCourses.CurrentRow == null || dgvCourses.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a course to edit.",
                    "Edit Course", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SetEditMode(true);
            dgvCourses.CurrentCell = dgvCourses.CurrentRow.Cells["Course Code"];
            dgvCourses.BeginEdit(true);
        }

        // Delete button
        private void btnDeleteCourse_Click(object? sender, EventArgs e)
        {
            DeleteSelectedCourse();
        }

        // Save (mo-insert sa bag-ong rows ug mo-update sa gi-edit nga rows)
        private void btnSaveCourses_Click(object? sender, EventArgs e)
        {
            if (courseTable == null) return;

            this.Validate();
            dgvCourses.EndEdit();
            BindingContext?[courseTable]?.EndCurrentEdit();

            DataRow[] changedRows = courseTable.Select(
                "", "", DataViewRowState.Added | DataViewRowState.ModifiedCurrent | DataViewRowState.Deleted);

            if (changedRows.Length == 0)
            {
                SetEditMode(false);
                MessageBox.Show("No changes to save.",
                    "Save Courses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 1. Check duplicate Course Codes sa tibuok grid before i-save sa MySQL
            var seenCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow row in courseTable.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;

                string code = Convert.ToString(row["Course Code"])?.Trim() ?? string.Empty;
                if (!string.IsNullOrEmpty(code) && !seenCodes.Add(code))
                {
                    MessageBox.Show($"Duplicate Course Code found in list: '{code}'.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // 2. Validate ang tanang Added ug Modified rows before mag-write sa DB
            var itemsToSave = new List<(DataRow Row, Course? Course)>();
            foreach (DataRow row in changedRows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    itemsToSave.Add((row, null));
                    continue;
                }

                string code = Convert.ToString(row["Course Code"])?.Trim() ?? string.Empty;
                string name = Convert.ToString(row["Course Name"])?.Trim() ?? string.Empty;
                string dept = Convert.ToString(row["Department"])?.Trim() ?? string.Empty;
                string desc = Convert.ToString(row["Description"])?.Trim() ?? string.Empty;
                string unitsText = Convert.ToString(row["Units"])?.Trim() ?? string.Empty;

                if (!int.TryParse(unitsText, out int units))
                {
                    MessageBox.Show($"Invalid Units value for course '{(string.IsNullOrEmpty(code) ? "(blank)" : code)}'. Enter a number from 1 to 12.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = (row["courseId"] != DBNull.Value && row["courseId"] != null)
                    ? Convert.ToInt32(row["courseId"])
                    : 0;

                Course course = new Course(
                    id,
                    code,
                    name,
                    units,
                    string.IsNullOrWhiteSpace(dept) ? null : dept,
                    string.IsNullOrWhiteSpace(desc) ? null : desc)
                {
                    CreatedBy = User.CurrentLoggedInUser?.UserId
                };

                if (!course.Validate(out string validationError))
                {
                    MessageBox.Show(validationError,
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                itemsToSave.Add((row, course));
            }

            // 3. I-save sa MySQL database
            foreach (var item in itemsToSave)
            {
                DataRow row = item.Row;

                if (row.RowState == DataRowState.Deleted)
                {
                    object origIdObj = row["courseId", DataRowVersion.Original];
                    if (origIdObj != DBNull.Value && origIdObj != null)
                    {
                        int deletedId = Convert.ToInt32(origIdObj);
                        if (!courseRepository.Delete(deletedId, out string deleteError))
                        {
                            MessageBox.Show($"Failed to delete course:\n{deleteError}",
                                "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    row.AcceptChanges();
                    continue;
                }

                Course course = item.Course!;
                bool isNew = row.RowState == DataRowState.Added || course.CourseId <= 0;

                if (!course.Save(out string saveError))
                {
                    MessageBox.Show($"Failed to save course '{course.CourseCode}':\n{saveError}",
                        "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // I-update dayon ang courseId sa row para dili ma-double insert kung naay error sa sunod nga row
                if (isNew && courseTable.Columns.Contains("courseId"))
                {
                    courseTable.Columns["courseId"]!.ReadOnly = false;
                    row["courseId"] = course.CourseId;
                    courseTable.Columns["courseId"]!.ReadOnly = true;
                }

                row.AcceptChanges();
            }

            LoadCourses();
            MessageBox.Show("Courses saved successfully!",
                "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Right-click selection sa DataGridView
        private void dgvCourses_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;

            DataGridView.HitTestInfo hit = dgvCourses.HitTest(e.X, e.Y);
            if (hit.RowIndex >= 0 && hit.ColumnIndex >= 0)
            {
                dgvCourses.ClearSelection();
                dgvCourses.CurrentCell = dgvCourses.Rows[hit.RowIndex].Cells[hit.ColumnIndex];
                dgvCourses.Rows[hit.RowIndex].Selected = true;
            }
        }

        // Right-click -> Delete Course
        private void tsmiDeleteCourse_Click(object? sender, EventArgs e)
        {
            DeleteSelectedCourse();
        }

        private void DeleteSelectedCourse()
        {
            if (courseTable == null || dgvCourses.CurrentRow == null || dgvCourses.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a course to delete.",
                    "Delete Course", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvCourses.CurrentRow.DataBoundItem is not DataRowView drv) return;

            dgvCourses.CancelEdit();

            DataRow row = drv.Row;
            string code = Convert.ToString(row["Course Code"])?.Trim() ?? string.Empty;
            string displayLabel = string.IsNullOrEmpty(code) ? "this unsaved course" : $"course '{code}'";

            DialogResult confirm = MessageBox.Show(
                $"Delete {displayLabel}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            // Kung bag-o pa ug wala pa na-save sa database
            if (row.RowState == DataRowState.Added || row["courseId"] == DBNull.Value)
            {
                row.Delete();
                if (!HasUnsavedChanges())
                    SetEditMode(false);
                return;
            }

            int courseId = Convert.ToInt32(row["courseId"]);
            if (!courseRepository.Delete(courseId, out string errorMessage))
            {
                MessageBox.Show($"Failed to delete course:\n{errorMessage}",
                    "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            row.Delete();
            row.AcceptChanges();

            if (!HasUnsavedChanges())
                SetEditMode(false);

            MessageBox.Show("Course deleted successfully.",
                "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvCourses_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("Invalid input. Please enter a whole number (1 to 12) for Units.",
                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            e.ThrowException = false;
        }
    }
}