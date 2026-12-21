namespace StudentManagementSystem.Control
{
    partial class SearchResultsControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true to free both managed and unmanaged resources; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            picSearchIcon = new PictureBox();
            lblSearchTitle = new Label();
            lblSearchQuery = new Label();
            pnlHeaderDivider = new Panel();
            pnlBody = new Panel();
            lblStudentsHeader = new Label();
            dgvStudents = new DataGridView();
            lblCoursesHeader = new Label();
            dgvCourses = new DataGridView();
            lblEnrollmentsHeader = new Label();
            dgvEnrollments = new DataGridView();
            picNoResults = new PictureBox();
            lblNoResults = new Label();
            lblNoResultsHint = new Label();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSearchIcon).BeginInit();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEnrollments).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picNoResults).BeginInit();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.BackColor = SystemColors.Control;
            pnlHeader.Controls.Add(pnlHeaderDivider);
            pnlHeader.Controls.Add(lblSearchQuery);
            pnlHeader.Controls.Add(lblSearchTitle);
            pnlHeader.Controls.Add(picSearchIcon);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 2, 3, 2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(704, 59);
            pnlHeader.TabIndex = 0;
            //
            // picSearchIcon
            //
            picSearchIcon.BackColor = Color.Transparent;
            picSearchIcon.Image = Properties.Resources.list;
            picSearchIcon.Location = new Point(22, 9);
            picSearchIcon.Margin = new Padding(3, 2, 3, 2);
            picSearchIcon.Name = "picSearchIcon";
            picSearchIcon.Size = new Size(43, 37);
            picSearchIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picSearchIcon.TabIndex = 3;
            picSearchIcon.TabStop = false;
            //
            // lblSearchTitle
            //
            lblSearchTitle.AutoSize = true;
            lblSearchTitle.BackColor = Color.Transparent;
            lblSearchTitle.Font = new Font("Century Gothic", 21.75F, FontStyle.Bold);
            lblSearchTitle.ForeColor = Color.FromArgb(15, 40, 84);
            lblSearchTitle.Location = new Point(71, 9);
            lblSearchTitle.Name = "lblSearchTitle";
            lblSearchTitle.Size = new Size(172, 36);
            lblSearchTitle.TabIndex = 4;
            lblSearchTitle.Text = "Search Results";
            //
            // lblSearchQuery
            //
            lblSearchQuery.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSearchQuery.BackColor = Color.Transparent;
            lblSearchQuery.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            lblSearchQuery.ForeColor = Color.FromArgb(90, 103, 124);
            lblSearchQuery.Location = new Point(280, 46);
            lblSearchQuery.Margin = new Padding(3, 2, 3, 2);
            lblSearchQuery.Name = "lblSearchQuery";
            lblSearchQuery.Size = new Size(400, 18);
            lblSearchQuery.TabIndex = 5;
            lblSearchQuery.Text = "Type in the search box to find records";
            lblSearchQuery.TextAlign = ContentAlignment.MiddleRight;
            //
            // pnlHeaderDivider
            //
            pnlHeaderDivider.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeaderDivider.BackColor = Color.FromArgb(212, 212, 212);
            pnlHeaderDivider.Location = new Point(21, 55);
            pnlHeaderDivider.Margin = new Padding(3, 2, 3, 2);
            pnlHeaderDivider.Name = "pnlHeaderDivider";
            pnlHeaderDivider.Size = new Size(655, 1);
            pnlHeaderDivider.TabIndex = 0;
            //
            // pnlBody
            //
            pnlBody.BackColor = SystemColors.Control;
            pnlBody.Controls.Add(picNoResults);
            pnlBody.Controls.Add(lblNoResults);
            pnlBody.Controls.Add(lblNoResultsHint);
            pnlBody.Controls.Add(dgvEnrollments);
            pnlBody.Controls.Add(lblEnrollmentsHeader);
            pnlBody.Controls.Add(dgvCourses);
            pnlBody.Controls.Add(lblCoursesHeader);
            pnlBody.Controls.Add(dgvStudents);
            pnlBody.Controls.Add(lblStudentsHeader);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 59);
            pnlBody.Margin = new Padding(3, 2, 3, 2);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(704, 401);
            pnlBody.TabIndex = 1;
            //
            // lblStudentsHeader
            //
            lblStudentsHeader.AutoSize = true;
            lblStudentsHeader.BackColor = Color.Transparent;
            lblStudentsHeader.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblStudentsHeader.ForeColor = Color.FromArgb(15, 40, 84);
            lblStudentsHeader.Location = new Point(24, 12);
            lblStudentsHeader.Name = "lblStudentsHeader";
            lblStudentsHeader.Size = new Size(90, 20);
            lblStudentsHeader.TabIndex = 0;
            lblStudentsHeader.Text = "Students";
            //
            // dgvStudents
            //
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(244, 248, 253);
            dataGridViewCellStyle1.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(214, 230, 255);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(15, 40, 84);
            dgvStudents.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = SystemColors.Control;
            dgvStudents.BorderStyle = BorderStyle.None;
            dgvStudents.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStudents.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvStudents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvStudents.ColumnHeadersHeight = 42;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle3.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(214, 230, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvStudents.DefaultCellStyle = dataGridViewCellStyle3;
            dgvStudents.EnableHeadersVisualStyles = false;
            dgvStudents.GridColor = Color.FromArgb(214, 230, 255);
            dgvStudents.Location = new Point(24, 35);
            dgvStudents.Margin = new Padding(3, 2, 3, 2);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.RowTemplate.Height = 34;
            dgvStudents.ScrollBars = ScrollBars.Vertical;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(656, 100);
            dgvStudents.TabIndex = 1;
            //
            // lblCoursesHeader
            //
            lblCoursesHeader.AutoSize = true;
            lblCoursesHeader.BackColor = Color.Transparent;
            lblCoursesHeader.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblCoursesHeader.ForeColor = Color.FromArgb(15, 40, 84);
            lblCoursesHeader.Location = new Point(24, 145);
            lblCoursesHeader.Name = "lblCoursesHeader";
            lblCoursesHeader.Size = new Size(80, 20);
            lblCoursesHeader.TabIndex = 2;
            lblCoursesHeader.Text = "Courses";
            //
            // dgvCourses
            //
            dgvCourses.AllowUserToAddRows = false;
            dgvCourses.AllowUserToDeleteRows = false;
            dgvCourses.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(244, 248, 253);
            dataGridViewCellStyle4.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(214, 230, 255);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(15, 40, 84);
            dgvCourses.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvCourses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourses.BackgroundColor = SystemColors.Control;
            dgvCourses.BorderStyle = BorderStyle.None;
            dgvCourses.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCourses.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvCourses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvCourses.ColumnHeadersHeight = 42;
            dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle6.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(214, 230, 255);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvCourses.DefaultCellStyle = dataGridViewCellStyle6;
            dgvCourses.EnableHeadersVisualStyles = false;
            dgvCourses.GridColor = Color.FromArgb(214, 230, 255);
            dgvCourses.Location = new Point(24, 168);
            dgvCourses.Margin = new Padding(3, 2, 3, 2);
            dgvCourses.MultiSelect = false;
            dgvCourses.Name = "dgvCourses";
            dgvCourses.ReadOnly = true;
            dgvCourses.RowHeadersVisible = false;
            dgvCourses.RowHeadersWidth = 51;
            dgvCourses.RowTemplate.Height = 34;
            dgvCourses.ScrollBars = ScrollBars.Vertical;
            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.Size = new Size(656, 100);
            dgvCourses.TabIndex = 3;
            //
            // lblEnrollmentsHeader
            //
            lblEnrollmentsHeader.AutoSize = true;
            lblEnrollmentsHeader.BackColor = Color.Transparent;
            lblEnrollmentsHeader.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblEnrollmentsHeader.ForeColor = Color.FromArgb(15, 40, 84);
            lblEnrollmentsHeader.Location = new Point(24, 278);
            lblEnrollmentsHeader.Name = "lblEnrollmentsHeader";
            lblEnrollmentsHeader.Size = new Size(118, 20);
            lblEnrollmentsHeader.TabIndex = 4;
            lblEnrollmentsHeader.Text = "Enrollments";
            //
            // dgvEnrollments
            //
            dgvEnrollments.AllowUserToAddRows = false;
            dgvEnrollments.AllowUserToDeleteRows = false;
            dgvEnrollments.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(244, 248, 253);
            dataGridViewCellStyle7.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(214, 230, 255);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(15, 40, 84);
            dgvEnrollments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dgvEnrollments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEnrollments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEnrollments.BackgroundColor = SystemColors.Control;
            dgvEnrollments.BorderStyle = BorderStyle.None;
            dgvEnrollments.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvEnrollments.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = Color.White;
            dataGridViewCellStyle8.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle8.SelectionForeColor = Color.White;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvEnrollments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dgvEnrollments.ColumnHeadersHeight = 42;
            dgvEnrollments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle9.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(214, 230, 255);
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvEnrollments.DefaultCellStyle = dataGridViewCellStyle9;
            dgvEnrollments.EnableHeadersVisualStyles = false;
            dgvEnrollments.GridColor = Color.FromArgb(214, 230, 255);
            dgvEnrollments.Location = new Point(24, 301);
            dgvEnrollments.Margin = new Padding(3, 2, 3, 2);
            dgvEnrollments.MultiSelect = false;
            dgvEnrollments.Name = "dgvEnrollments";
            dgvEnrollments.ReadOnly = true;
            dgvEnrollments.RowHeadersVisible = false;
            dgvEnrollments.RowHeadersWidth = 51;
            dgvEnrollments.RowTemplate.Height = 34;
            dgvEnrollments.ScrollBars = ScrollBars.Vertical;
            dgvEnrollments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEnrollments.Size = new Size(656, 100);
            dgvEnrollments.TabIndex = 5;
            //
            // picNoResults
            //
            picNoResults.BackColor = Color.Transparent;
            picNoResults.Image = Properties.Resources.mainform;
            picNoResults.Location = new Point(304, 70);
            picNoResults.Name = "picNoResults";
            picNoResults.Size = new Size(96, 70);
            picNoResults.SizeMode = PictureBoxSizeMode.Zoom;
            picNoResults.TabIndex = 6;
            picNoResults.TabStop = false;
            picNoResults.Visible = false;
            //
            // lblNoResults
            //
            lblNoResults.BackColor = Color.Transparent;
            lblNoResults.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold);
            lblNoResults.ForeColor = Color.FromArgb(15, 40, 84);
            lblNoResults.Location = new Point(52, 152);
            lblNoResults.Name = "lblNoResults";
            lblNoResults.Size = new Size(600, 30);
            lblNoResults.TabIndex = 7;
            lblNoResults.Text = "No results found";
            lblNoResults.TextAlign = ContentAlignment.MiddleCenter;
            lblNoResults.Visible = false;
            //
            // lblNoResultsHint
            //
            lblNoResultsHint.BackColor = Color.Transparent;
            lblNoResultsHint.Font = new Font("Century Gothic", 9.75F);
            lblNoResultsHint.ForeColor = Color.FromArgb(90, 103, 124);
            lblNoResultsHint.Location = new Point(52, 190);
            lblNoResultsHint.Name = "lblNoResultsHint";
            lblNoResultsHint.Size = new Size(600, 40);
            lblNoResultsHint.TabIndex = 8;
            lblNoResultsHint.Text = "Try a different keyword, or press ESC to clear the search.";
            lblNoResultsHint.TextAlign = ContentAlignment.MiddleCenter;
            lblNoResultsHint.Visible = false;
            //
            // SearchResultsControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 2, 3, 2);
            Name = "SearchResultsControl";
            Size = new Size(704, 460);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picSearchIcon).EndInit();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEnrollments).EndInit();
            ((System.ComponentModel.ISupportInitialize)picNoResults).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private PictureBox picSearchIcon;
        private Label lblSearchTitle;
        private Label lblSearchQuery;
        private Panel pnlHeaderDivider;
        private Panel pnlBody;
        private Label lblStudentsHeader;
        private DataGridView dgvStudents;
        private Label lblCoursesHeader;
        private DataGridView dgvCourses;
        private Label lblEnrollmentsHeader;
        private DataGridView dgvEnrollments;
        private PictureBox picNoResults;
        private Label lblNoResults;
        private Label lblNoResultsHint;
    }
}
