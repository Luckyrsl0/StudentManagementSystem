namespace StudentManagementSystem.Control
{
    partial class Course_Control
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            lblCourseListTitle = new Label();
            picCourseIcon = new PictureBox();
            pnlHeaderDivider = new Panel();
            dgvCourses = new DataGridView();
            cmsCourses = new ContextMenuStrip(components);
            tsmiDeleteCourse = new ToolStripMenuItem();
            btnAddCourse = new Button();
            btnEditCourse = new Button();
            btnDeleteCourse = new Button();
            btnSaveCourses = new Button();
            ((System.ComponentModel.ISupportInitialize)picCourseIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            cmsCourses.SuspendLayout();
            SuspendLayout();
            // 
            // lblCourseListTitle
            // 
            lblCourseListTitle.Font = new Font("Century Gothic", 21.75F, FontStyle.Bold);
            lblCourseListTitle.ForeColor = Color.FromArgb(15, 40, 84);
            lblCourseListTitle.Location = new Point(70, 11);
            lblCourseListTitle.Name = "lblCourseListTitle";
            lblCourseListTitle.Size = new Size(253, 36);
            lblCourseListTitle.TabIndex = 1;
            lblCourseListTitle.Text = "Course List";
            // 
            // picCourseIcon
            // 
            picCourseIcon.Image = Properties.Resources.mail;
            picCourseIcon.Location = new Point(21, 10);
            picCourseIcon.Name = "picCourseIcon";
            picCourseIcon.Size = new Size(43, 37);
            picCourseIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picCourseIcon.TabIndex = 2;
            picCourseIcon.TabStop = false;
            // 
            // pnlHeaderDivider
            // 
            pnlHeaderDivider.BackColor = Color.FromArgb(212, 212, 212);
            pnlHeaderDivider.Location = new Point(21, 55);
            pnlHeaderDivider.Name = "pnlHeaderDivider";
            pnlHeaderDivider.Size = new Size(676, 1);
            pnlHeaderDivider.TabIndex = 6;
            // 
            // dgvCourses
            // 
            dgvCourses.AllowUserToAddRows = false;
            dgvCourses.AllowUserToDeleteRows = false;
            dgvCourses.AllowUserToResizeRows = false;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(214, 230, 255);
            dataGridViewCellStyle10.ForeColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(73, 136, 196);
            dataGridViewCellStyle10.SelectionForeColor = Color.White;
            dgvCourses.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            dgvCourses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourses.BackgroundColor = Color.White;
            dgvCourses.BorderStyle = BorderStyle.None;
            dgvCourses.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCourses.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle11.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            dataGridViewCellStyle11.ForeColor = Color.White;
            dataGridViewCellStyle11.SelectionBackColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle11.SelectionForeColor = Color.White;
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
            dgvCourses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            dgvCourses.ColumnHeadersHeight = 34;
            dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCourses.ContextMenuStrip = cmsCourses;
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = Color.White;
            dataGridViewCellStyle12.Font = new Font("Century Gothic", 9F);
            dataGridViewCellStyle12.ForeColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle12.Padding = new Padding(4, 0, 0, 0);
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(73, 136, 196);
            dataGridViewCellStyle12.SelectionForeColor = Color.White;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.False;
            dgvCourses.DefaultCellStyle = dataGridViewCellStyle12;
            dgvCourses.EnableHeadersVisualStyles = false;
            dgvCourses.GridColor = Color.FromArgb(189, 232, 245);
            dgvCourses.Location = new Point(20, 62);
            dgvCourses.MultiSelect = false;
            dgvCourses.Name = "dgvCourses";
            dgvCourses.ReadOnly = true;
            dgvCourses.RowHeadersVisible = false;
            dgvCourses.RowTemplate.Height = 30;
            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.Size = new Size(677, 331);
            dgvCourses.TabIndex = 7;
            dgvCourses.DataError += dgvCourses_DataError;
            dgvCourses.MouseDown += dgvCourses_MouseDown;
            // 
            // cmsCourses
            // 
            cmsCourses.Items.AddRange(new ToolStripItem[] { tsmiDeleteCourse });
            cmsCourses.Name = "cmsCourses";
            cmsCourses.Size = new Size(153, 26);
            // 
            // tsmiDeleteCourse
            // 
            tsmiDeleteCourse.Name = "tsmiDeleteCourse";
            tsmiDeleteCourse.Size = new Size(152, 22);
            tsmiDeleteCourse.Text = "Delete Course";
            tsmiDeleteCourse.Click += tsmiDeleteCourse_Click;
            // 
            // btnAddCourse
            // 
            btnAddCourse.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAddCourse.BackColor = Color.FromArgb(15, 40, 84);
            btnAddCourse.Cursor = Cursors.Hand;
            btnAddCourse.FlatAppearance.BorderSize = 0;
            btnAddCourse.FlatAppearance.MouseDownBackColor = Color.FromArgb(28, 77, 141);
            btnAddCourse.FlatAppearance.MouseOverBackColor = Color.FromArgb(28, 77, 141);
            btnAddCourse.FlatStyle = FlatStyle.Flat;
            btnAddCourse.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            btnAddCourse.ForeColor = Color.White;
            btnAddCourse.Location = new Point(159, 399);
            btnAddCourse.Name = "btnAddCourse";
            btnAddCourse.Size = new Size(130, 45);
            btnAddCourse.TabIndex = 8;
            btnAddCourse.Text = "+  Add Course";
            btnAddCourse.UseVisualStyleBackColor = false;
            btnAddCourse.Click += btnAddCourse_Click;
            // 
            // btnEditCourse
            // 
            btnEditCourse.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEditCourse.BackColor = Color.FromArgb(28, 77, 141);
            btnEditCourse.Cursor = Cursors.Hand;
            btnEditCourse.FlatAppearance.BorderSize = 0;
            btnEditCourse.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 40, 84);
            btnEditCourse.FlatAppearance.MouseOverBackColor = Color.FromArgb(73, 136, 196);
            btnEditCourse.FlatStyle = FlatStyle.Flat;
            btnEditCourse.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            btnEditCourse.ForeColor = Color.White;
            btnEditCourse.Location = new Point(295, 399);
            btnEditCourse.Name = "btnEditCourse";
            btnEditCourse.Size = new Size(130, 45);
            btnEditCourse.TabIndex = 9;
            btnEditCourse.Text = "Edit";
            btnEditCourse.UseVisualStyleBackColor = false;
            btnEditCourse.Click += btnEditCourse_Click;
            // 
            // btnDeleteCourse
            // 
            btnDeleteCourse.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDeleteCourse.BackColor = Color.FromArgb(192, 57, 43);
            btnDeleteCourse.Cursor = Cursors.Hand;
            btnDeleteCourse.FlatAppearance.BorderSize = 0;
            btnDeleteCourse.FlatAppearance.MouseDownBackColor = Color.FromArgb(150, 40, 27);
            btnDeleteCourse.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 76, 60);
            btnDeleteCourse.FlatStyle = FlatStyle.Flat;
            btnDeleteCourse.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            btnDeleteCourse.ForeColor = Color.White;
            btnDeleteCourse.Location = new Point(431, 399);
            btnDeleteCourse.Name = "btnDeleteCourse";
            btnDeleteCourse.Size = new Size(130, 45);
            btnDeleteCourse.TabIndex = 10;
            btnDeleteCourse.Text = "Delete";
            btnDeleteCourse.UseVisualStyleBackColor = false;
            btnDeleteCourse.Click += btnDeleteCourse_Click;
            // 
            // btnSaveCourses
            // 
            btnSaveCourses.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSaveCourses.BackColor = Color.FromArgb(123, 175, 212);
            btnSaveCourses.Cursor = Cursors.Hand;
            btnSaveCourses.FlatAppearance.BorderSize = 0;
            btnSaveCourses.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 40, 84);
            btnSaveCourses.FlatAppearance.MouseOverBackColor = Color.FromArgb(73, 136, 196);
            btnSaveCourses.FlatStyle = FlatStyle.Flat;
            btnSaveCourses.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            btnSaveCourses.ForeColor = Color.White;
            btnSaveCourses.Location = new Point(567, 399);
            btnSaveCourses.Name = "btnSaveCourses";
            btnSaveCourses.Size = new Size(130, 45);
            btnSaveCourses.TabIndex = 11;
            btnSaveCourses.Text = "Save";
            btnSaveCourses.UseVisualStyleBackColor = false;
            btnSaveCourses.Click += btnSaveCourses_Click;
            // 
            // Course_Control
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(btnSaveCourses);
            Controls.Add(btnDeleteCourse);
            Controls.Add(btnEditCourse);
            Controls.Add(btnAddCourse);
            Controls.Add(dgvCourses);
            Controls.Add(pnlHeaderDivider);
            Controls.Add(picCourseIcon);
            Controls.Add(lblCourseListTitle);
            Name = "Course_Control";
            Size = new Size(704, 460);
            Load += Course_Control_Load;
            ((System.ComponentModel.ISupportInitialize)picCourseIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            cmsCourses.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblCourseListTitle;
        private PictureBox picCourseIcon;
        private Panel pnlHeaderDivider;
        private DataGridView dgvCourses;
        private ContextMenuStrip cmsCourses;
        private ToolStripMenuItem tsmiDeleteCourse;
        private Button btnAddCourse;
        private Button btnEditCourse;
        private Button btnDeleteCourse;
        private Button btnSaveCourses;
    }
}