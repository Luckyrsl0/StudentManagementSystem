namespace StudentManagementSystem.Control
{
    partial class EnrollStudentFormControl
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
            pnlHeader = new Panel();
            pnlHeaderDivider = new Panel();
            lblFormTitle = new Label();
            picFormIcon = new PictureBox();
            pnlBody = new Panel();
            pnlFormCard = new Panel();
            pnlCardInner = new Panel();
            lblStudent = new Label();
            cmbStudent = new ComboBox();
            lblCourse = new Label();
            cmbCourse = new ComboBox();
            lblSchoolYear = new Label();
            txtSchoolYear = new TextBox();
            lblSemester = new Label();
            cmbSemester = new ComboBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            lblEnrollmentDate = new Label();
            dtpEnrollmentDate = new DateTimePicker();
            pnlFooter = new Panel();
            pnlFooterBorder = new Panel();
            btnCancel = new Button();
            btnSaveEnrollment = new Button();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFormIcon).BeginInit();
            pnlBody.SuspendLayout();
            pnlFormCard.SuspendLayout();
            pnlCardInner.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = SystemColors.Control;
            pnlHeader.Controls.Add(pnlHeaderDivider);
            pnlHeader.Controls.Add(lblFormTitle);
            pnlHeader.Controls.Add(picFormIcon);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 2, 3, 2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(704, 59);
            pnlHeader.TabIndex = 0;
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
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.BackColor = Color.Transparent;
            lblFormTitle.Font = new Font("Century Gothic", 21.75F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(15, 40, 84);
            lblFormTitle.Location = new Point(71, 9);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(216, 36);
            lblFormTitle.TabIndex = 2;
            lblFormTitle.Text = "Enroll Student";
            // 
            // picFormIcon
            // 
            picFormIcon.BackColor = Color.Transparent;
            picFormIcon.Image = Properties.Resources.list;
            picFormIcon.Location = new Point(22, 9);
            picFormIcon.Margin = new Padding(3, 2, 3, 2);
            picFormIcon.Name = "picFormIcon";
            picFormIcon.Size = new Size(43, 37);
            picFormIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picFormIcon.TabIndex = 3;
            picFormIcon.TabStop = false;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = SystemColors.Control;
            pnlBody.Controls.Add(pnlFormCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 59);
            pnlBody.Margin = new Padding(3, 2, 3, 2);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(24, 18, 24, 18);
            pnlBody.Size = new Size(704, 334);
            pnlBody.TabIndex = 1;
            // 
            // pnlFormCard
            // 
            pnlFormCard.BackColor = Color.FromArgb(214, 230, 255);
            pnlFormCard.Controls.Add(pnlCardInner);
            pnlFormCard.Dock = DockStyle.Fill;
            pnlFormCard.Location = new Point(24, 18);
            pnlFormCard.Margin = new Padding(3, 2, 3, 2);
            pnlFormCard.Name = "pnlFormCard";
            pnlFormCard.Padding = new Padding(1);
            pnlFormCard.Size = new Size(656, 298);
            pnlFormCard.TabIndex = 0;
            // 
            // pnlCardInner
            // 
            pnlCardInner.BackColor = Color.White;
            pnlCardInner.Controls.Add(dtpEnrollmentDate);
            pnlCardInner.Controls.Add(lblEnrollmentDate);
            pnlCardInner.Controls.Add(cmbStatus);
            pnlCardInner.Controls.Add(lblStatus);
            pnlCardInner.Controls.Add(cmbSemester);
            pnlCardInner.Controls.Add(lblSemester);
            pnlCardInner.Controls.Add(txtSchoolYear);
            pnlCardInner.Controls.Add(lblSchoolYear);
            pnlCardInner.Controls.Add(cmbCourse);
            pnlCardInner.Controls.Add(lblCourse);
            pnlCardInner.Controls.Add(cmbStudent);
            pnlCardInner.Controls.Add(lblStudent);
            pnlCardInner.Dock = DockStyle.Fill;
            pnlCardInner.Location = new Point(1, 1);
            pnlCardInner.Name = "pnlCardInner";
            pnlCardInner.Size = new Size(654, 296);
            pnlCardInner.TabIndex = 0;
            // 
            // lblStudent
            // 
            lblStudent.AutoSize = true;
            lblStudent.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStudent.ForeColor = Color.FromArgb(15, 40, 84);
            lblStudent.Location = new Point(32, 26);
            lblStudent.Name = "lblStudent";
            lblStudent.Size = new Size(51, 15);
            lblStudent.TabIndex = 0;
            lblStudent.Text = "Student";
            // 
            // cmbStudent
            // 
            cmbStudent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudent.Font = new Font("Segoe UI", 9.5F);
            cmbStudent.FormattingEnabled = true;
            cmbStudent.Location = new Point(32, 48);
            cmbStudent.Name = "cmbStudent";
            cmbStudent.Size = new Size(590, 25);
            cmbStudent.TabIndex = 1;
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCourse.ForeColor = Color.FromArgb(15, 40, 84);
            lblCourse.Location = new Point(32, 92);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(46, 15);
            lblCourse.TabIndex = 2;
            lblCourse.Text = "Course";
            // 
            // cmbCourse
            // 
            cmbCourse.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCourse.Font = new Font("Segoe UI", 9.5F);
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(32, 114);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(590, 25);
            cmbCourse.TabIndex = 3;
            // 
            // lblSchoolYear
            // 
            lblSchoolYear.AutoSize = true;
            lblSchoolYear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSchoolYear.ForeColor = Color.FromArgb(15, 40, 84);
            lblSchoolYear.Location = new Point(32, 158);
            lblSchoolYear.Name = "lblSchoolYear";
            lblSchoolYear.Size = new Size(73, 15);
            lblSchoolYear.TabIndex = 4;
            lblSchoolYear.Text = "School Year";
            // 
            // txtSchoolYear
            // 
            txtSchoolYear.Font = new Font("Segoe UI", 9.5F);
            txtSchoolYear.Location = new Point(32, 180);
            txtSchoolYear.Name = "txtSchoolYear";
            txtSchoolYear.PlaceholderText = "e.g. 2026-2027";
            txtSchoolYear.Size = new Size(282, 24);
            txtSchoolYear.TabIndex = 5;
            // 
            // lblSemester
            // 
            lblSemester.AutoSize = true;
            lblSemester.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSemester.ForeColor = Color.FromArgb(15, 40, 84);
            lblSemester.Location = new Point(340, 158);
            lblSemester.Name = "lblSemester";
            lblSemester.Size = new Size(59, 15);
            lblSemester.TabIndex = 6;
            lblSemester.Text = "Semester";
            // 
            // cmbSemester
            // 
            cmbSemester.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSemester.Font = new Font("Segoe UI", 9.5F);
            cmbSemester.FormattingEnabled = true;
            cmbSemester.Items.AddRange(new object[] { "1st Semester", "2nd Semester", "Summer" });
            cmbSemester.Location = new Point(340, 180);
            cmbSemester.Name = "cmbSemester";
            cmbSemester.Size = new Size(282, 25);
            cmbSemester.TabIndex = 7;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(15, 40, 84);
            lblStatus.Location = new Point(32, 222);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(41, 15);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Status";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 9.5F);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Enrolled", "Completed", "Dropped" });
            cmbStatus.Location = new Point(32, 244);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(282, 25);
            cmbStatus.TabIndex = 9;
            // 
            // lblEnrollmentDate
            // 
            lblEnrollmentDate.AutoSize = true;
            lblEnrollmentDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEnrollmentDate.ForeColor = Color.FromArgb(15, 40, 84);
            lblEnrollmentDate.Location = new Point(340, 222);
            lblEnrollmentDate.Name = "lblEnrollmentDate";
            lblEnrollmentDate.Size = new Size(98, 15);
            lblEnrollmentDate.TabIndex = 10;
            lblEnrollmentDate.Text = "Enrollment Date";
            // 
            // dtpEnrollmentDate
            // 
            dtpEnrollmentDate.Font = new Font("Segoe UI", 9.5F);
            dtpEnrollmentDate.Format = DateTimePickerFormat.Short;
            dtpEnrollmentDate.Location = new Point(340, 244);
            dtpEnrollmentDate.Name = "dtpEnrollmentDate";
            dtpEnrollmentDate.Size = new Size(282, 24);
            dtpEnrollmentDate.TabIndex = 11;
            // 
            // pnlFooterBorder
            // 
            pnlFooterBorder.BackColor = Color.FromArgb(214, 230, 255);
            pnlFooterBorder.Dock = DockStyle.Top;
            pnlFooterBorder.Location = new Point(0, 0);
            pnlFooterBorder.Margin = new Padding(3, 2, 3, 2);
            pnlFooterBorder.Name = "pnlFooterBorder";
            pnlFooterBorder.Size = new Size(704, 1);
            pnlFooterBorder.TabIndex = 3;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = SystemColors.Control;
            pnlFooter.BackgroundImage = Properties.Resources.wave2;
            pnlFooter.BackgroundImageLayout = ImageLayout.Stretch;
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(btnSaveEnrollment);
            pnlFooter.Controls.Add(pnlFooterBorder);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 393);
            pnlFooter.Margin = new Padding(3, 2, 3, 2);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(704, 67);
            pnlFooter.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.BackColor = Color.FromArgb(108, 117, 125);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(73, 80, 87);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(134, 142, 150);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(416, 13);
            btnCancel.Margin = new Padding(3, 2, 3, 2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 39);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSaveEnrollment
            // 
            btnSaveEnrollment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveEnrollment.BackColor = Color.FromArgb(28, 77, 189);
            btnSaveEnrollment.Cursor = Cursors.Hand;
            btnSaveEnrollment.FlatAppearance.BorderSize = 0;
            btnSaveEnrollment.FlatAppearance.MouseDownBackColor = Color.FromArgb(42, 79, 122);
            btnSaveEnrollment.FlatAppearance.MouseOverBackColor = Color.FromArgb(28, 77, 141);
            btnSaveEnrollment.FlatStyle = FlatStyle.Flat;
            btnSaveEnrollment.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            btnSaveEnrollment.ForeColor = Color.White;
            btnSaveEnrollment.Location = new Point(540, 13);
            btnSaveEnrollment.Margin = new Padding(3, 2, 3, 2);
            btnSaveEnrollment.Name = "btnSaveEnrollment";
            btnSaveEnrollment.Size = new Size(140, 39);
            btnSaveEnrollment.TabIndex = 1;
            btnSaveEnrollment.Text = "Enroll";
            btnSaveEnrollment.UseVisualStyleBackColor = false;
            btnSaveEnrollment.Click += btnSaveEnrollment_Click;
            // 
            // EnrollStudentFormControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pnlBody);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 2, 3, 2);
            Name = "EnrollStudentFormControl";
            Size = new Size(704, 460);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picFormIcon).EndInit();
            pnlBody.ResumeLayout(false);
            pnlFormCard.ResumeLayout(false);
            pnlCardInner.ResumeLayout(false);
            pnlCardInner.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlHeaderDivider;
        private PictureBox picFormIcon;
        private Label lblFormTitle;

        private Panel pnlBody;
        private Panel pnlFormCard;
        private Panel pnlCardInner;
        private Label lblStudent;
        private ComboBox cmbStudent;
        private Label lblCourse;
        private ComboBox cmbCourse;
        private Label lblSchoolYear;
        private TextBox txtSchoolYear;
        private Label lblSemester;
        private ComboBox cmbSemester;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Label lblEnrollmentDate;
        private DateTimePicker dtpEnrollmentDate;

        private Panel pnlFooter;
        private Panel pnlFooterBorder;
        private Button btnCancel;
        private Button btnSaveEnrollment;
    }
}