using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StudentManagementSystem.Control
{
    /// <summary>
    /// Global search results view nga gipakita kung mag-type ang user sa
    /// Sidebar Search sa MainForm. Naka-3 sections ni: Students, Courses,
    /// ug Enrollments - tanan gikan sa usa ka search text.
    ///
    /// Kini ang naka-implement sa ISearchableControl para kung na-search na
    /// ug magtype pa gihapon ang user, ma-update gihapon ang results live.
    /// </summary>
    public partial class SearchResultsControl : UserControl, ISearchableControl
    {
        private readonly StudentRepository studentRepository = new StudentRepository();
        private readonly CourseRepository courseRepository = new CourseRepository();
        private readonly EnrollmentRepository enrollmentRepository = new EnrollmentRepository();

        // Ang pinakabag-o nga search text (null kung wala pa)
        private string? currentSearchText;

        public SearchResultsControl()
        {
            InitializeComponent();

            // Kung maresize ang window, i-layout pag-usab ang sections
            // para magpadayon ang sakto nga stacking.
            pnlBody.Resize += PnlBody_Resize;
        }

        private void PnlBody_Resize(object? sender, EventArgs e)
        {
            if (dgvStudents.Visible || dgvCourses.Visible || dgvEnrollments.Visible)
            {
                LayoutSections();
            }
        }

        /// <summary>
        /// Modala ang bag-ong search text, i-run ang tulo ka SQL search
        /// queries (students, courses, enrollments), ug i-display ang results
        /// sa tulo ka sections. Tawagon ni sa MainForm kada keystroke kung
        /// kini ang aktibo nga view.
        /// </summary>
        public void ApplySearch(string searchText)
        {
            string trimmed = (searchText ?? string.Empty).Trim();
            currentSearchText = trimmed;

            // Kung way text na, ipakita ang empty state
            if (trimmed.Length == 0)
            {
                ShowEmptyState();
                return;
            }

            // Itago una ang no-results state samtang naga-search
            lblNoResults.Visible = false;
            lblNoResultsHint.Visible = false;
            picNoResults.Visible = false;

            lblSearchQuery.Text = $"Searching for: \"{trimmed}\"";

            try
            {
                DataTable studentResults = studentRepository.SearchStudents(trimmed);
                DataTable courseResults = courseRepository.SearchCourses(trimmed);
                DataTable enrollmentResults = enrollmentRepository.SearchEnrollments(trimmed);

                dgvStudents.DataSource = studentResults;
                dgvCourses.DataSource = courseResults;
                dgvEnrollments.DataSource = enrollmentResults;

                ConfigureGrid(dgvStudents);
                ConfigureGrid(dgvCourses);
                ConfigureGrid(dgvEnrollments);

                HideColumn(dgvStudents, "Birth Date");
                HideColumn(dgvCourses, "courseId");
                HideColumn(dgvEnrollments, "enrollmentId");
                HideColumn(dgvEnrollments, "courseId");

                bool anyResults = studentResults.Rows.Count > 0
                    || courseResults.Rows.Count > 0
                    || enrollmentResults.Rows.Count > 0;

                if (anyResults)
                {
                    lblStudentsHeader.Text = $"Students ({studentResults.Rows.Count})";
                    lblCoursesHeader.Text = $"Courses ({courseResults.Rows.Count})";
                    lblEnrollmentsHeader.Text = $"Enrollments ({enrollmentResults.Rows.Count})";

                    lblStudentsHeader.Visible = studentResults.Rows.Count > 0;
                    dgvStudents.Visible = studentResults.Rows.Count > 0;

                    lblCoursesHeader.Visible = courseResults.Rows.Count > 0;
                    dgvCourses.Visible = courseResults.Rows.Count > 0;

                    lblEnrollmentsHeader.Visible = enrollmentResults.Rows.Count > 0;
                    dgvEnrollments.Visible = enrollmentResults.Rows.Count > 0;

                    LayoutSections();

                    lblNoResults.Visible = false;
                    lblNoResultsHint.Visible = false;
                    picNoResults.Visible = false;
                }
                else
                {
                    ShowEmptyState($"No results found for \"{trimmed}\"");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search failed:\n{ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tawagon sa MainForm kung manglimpyo na ang sidebar search box.
        /// Wala may madungog dinhi kay ang MainForm mismo ang mo-close niini.
        /// </summary>
        public void ClearSearch()
        {
            currentSearchText = null;
            ShowEmptyState();
        }

        private void ShowEmptyState(string? message = null)
        {
            dgvStudents.DataSource = null;
            dgvCourses.DataSource = null;
            dgvEnrollments.DataSource = null;

            lblStudentsHeader.Visible = false;
            dgvStudents.Visible = false;
            lblCoursesHeader.Visible = false;
            dgvCourses.Visible = false;
            lblEnrollmentsHeader.Visible = false;
            dgvEnrollments.Visible = false;

            lblNoResults.Visible = true;
            lblNoResultsHint.Visible = true;
            picNoResults.Visible = true;

            if (!string.IsNullOrEmpty(message))
            {
                lblNoResults.Text = message;
                lblNoResultsHint.Text = "Check the spelling or try a shorter keyword. Press ESC to clear the search.";
            }
            else
            {
                lblNoResults.Text = "Search the whole system";
                lblNoResultsHint.Text = "Type in the search box to find students, courses, and enrollments.";
            }

            lblSearchQuery.Text = message == null
                ? "Type in the search box to find records"
                : lblSearchQuery.Text;
        }

        /// <summary>
        /// Dynamic stacking sa mga sections nga dili gyud mag-overflow sa
        /// panel. Kung daghan ang results sa tanang sections, i-scale down
        /// ang matag grid (naay internal scroll ang grid para sa uban),
        /// ug ang katapusang section mokuha sa sobrang espasyo.
        /// </summary>
        private void LayoutSections()
        {
            const int rowHeight = 34;
            const int headerHeight = 42;
            const int labelHeight = 20;
            const int gapAfterLabel = 6;
            const int leftMargin = 24;
            const int sectionGap = 14;
            const int topStart = 12;

            int available = pnlBody.ClientSize.Height - topStart;
            int gridWidth = pnlBody.ClientSize.Width - leftMargin * 2;
            if (available < 100 || gridWidth < 50) return; // dili pa na-layout

            // Tigom ang visible sections (label, grid, row count)
            var sections = new List<(Label Label, DataGridView Grid, int Rows)>();
            if (lblStudentsHeader.Visible)
                sections.Add((lblStudentsHeader, dgvStudents, dgvStudents.Rows.Count));
            if (lblCoursesHeader.Visible)
                sections.Add((lblCoursesHeader, dgvCourses, dgvCourses.Rows.Count));
            if (lblEnrollmentsHeader.Visible)
                sections.Add((lblEnrollmentsHeader, dgvEnrollments, dgvEnrollments.Rows.Count));

            if (sections.Count == 0) return;

            int perSectionOverhead = labelHeight + gapAfterLabel;
            int totalGaps = perSectionOverhead * sections.Count + sectionGap * (sections.Count - 1);
            int availableForGrids = Math.Max(available - totalGaps, 0);

            // Preferred height sa matag grid: header + actual rows (max 8)
            int[] preferred = sections
                .Select(s => headerHeight + Math.Min(s.Rows, 8) * rowHeight)
                .ToArray();

            int minGridHeight = headerHeight + rowHeight; // at least 1 row
            int[] finalHeights = new int[sections.Count];

            if (preferred.Sum() <= availableForGrids)
            {
                // Kasya ra tanan - gamiton ang preferred heights
                for (int i = 0; i < sections.Count; i++)
                    finalHeights[i] = Math.Max(preferred[i], minGridHeight);
            }
            else
            {
                // Sobra - i-scale down proporsyon sa matag grid
                double scale = (double)availableForGrids / preferred.Sum();
                for (int i = 0; i < sections.Count; i++)
                {
                    finalHeights[i] = Math.Max(minGridHeight, (int)(preferred[i] * scale));
                }
            }

            // Ang sobrang espasyo, hatag sa katapusang section para dili
            // bakante ang ubos ug para makita pa ang daghang rows didto.
            int used = finalHeights.Sum() + totalGaps;
            if (used < available)
                finalHeights[sections.Count - 1] += available - used;

            // Ibutang na ang matag section
            int currentTop = topStart;
            for (int i = 0; i < sections.Count; i++)
            {
                var (label, grid, _) = sections[i];

                label.Location = new Point(leftMargin, currentTop);
                currentTop += labelHeight + gapAfterLabel;

                grid.Location = new Point(leftMargin, currentTop);
                grid.Size = new Size(gridWidth, finalHeights[i]);
                currentTop += finalHeights[i] + sectionGap;
            }
        }

        private void ConfigureGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;

            if (grid.Columns.Contains("Date Enrolled"))
                grid.Columns["Date Enrolled"]!.DefaultCellStyle.Format = "yyyy-MM-dd";
        }

        private void HideColumn(DataGridView grid, string columnName)
        {
            if (grid.Columns.Contains(columnName))
                grid.Columns[columnName]!.Visible = false;
        }
    }
}