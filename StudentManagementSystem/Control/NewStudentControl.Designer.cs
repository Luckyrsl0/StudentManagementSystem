namespace StudentManagementSystem.Control
{
    partial class NewStudentControl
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
            pnlHeaderAccent = new Panel();
            lblTitle = new Label();
            picIcon = new PictureBox();
            pnlBody = new Panel();
            pnlAcademicCard = new Panel();
            lblAcademicTitle = new Label();
            lblProgram = new Label();
            lblYearLevel = new Label();
            lblEmail = new Label();
            pnlProgramBox = new Panel();
            pnlProgramField = new Panel();
            txtProgram = new TextBox();
            pnlYearLevelBox = new Panel();
            pnlYearLevelField = new Panel();
            cboYearLevel = new ComboBox();
            pnlEmailBox = new Panel();
            pnlEmailField = new Panel();
            txtEmail = new TextBox();
            pnlPersonalCard = new Panel();
            lblPersonalTitle = new Label();
            lblStudentId = new Label();
            lblBirthDate = new Label();
            lblFirstName = new Label();
            lblLastName = new Label();
            pnlStudentIdBox = new Panel();
            pnlStudentIdField = new Panel();
            mtxtStudentId = new MaskedTextBox();
            pnlBirthDateBox = new Panel();
            pnlBirthDateField = new Panel();
            dtpBirthDate = new DateTimePicker();
            pnlFirstNameBox = new Panel();
            pnlFirstNameField = new Panel();
            txtFirstName = new TextBox();
            pnlLastNameBox = new Panel();
            pnlLastNameField = new Panel();
            txtLastName = new TextBox();
            pnlFooterBorder = new Panel();
            btnClear = new Button();
            pnlFooter = new Panel();
            btnSave = new Button();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picIcon).BeginInit();
            pnlBody.SuspendLayout();
            pnlAcademicCard.SuspendLayout();
            pnlProgramBox.SuspendLayout();
            pnlProgramField.SuspendLayout();
            pnlYearLevelBox.SuspendLayout();
            pnlYearLevelField.SuspendLayout();
            pnlEmailBox.SuspendLayout();
            pnlEmailField.SuspendLayout();
            pnlPersonalCard.SuspendLayout();
            pnlStudentIdBox.SuspendLayout();
            pnlStudentIdField.SuspendLayout();
            pnlBirthDateBox.SuspendLayout();
            pnlBirthDateField.SuspendLayout();
            pnlFirstNameBox.SuspendLayout();
            pnlFirstNameField.SuspendLayout();
            pnlLastNameBox.SuspendLayout();
            pnlLastNameField.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = SystemColors.Control;
            pnlHeader.Controls.Add(pnlHeaderAccent);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(picIcon);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 2, 3, 2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(704, 62);
            pnlHeader.TabIndex = 0;
            // 
            // pnlHeaderAccent
            // 
            pnlHeaderAccent.BackColor = Color.FromArgb(212, 212, 212);
            pnlHeaderAccent.Dock = DockStyle.Bottom;
            pnlHeaderAccent.Location = new Point(0, 61);
            pnlHeaderAccent.Margin = new Padding(3, 2, 3, 2);
            pnlHeaderAccent.Name = "pnlHeaderAccent";
            pnlHeaderAccent.Size = new Size(704, 1);
            pnlHeaderAccent.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Century Gothic", 21.75F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 40, 84);
            lblTitle.Location = new Point(73, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(363, 36);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "New Student Registration";
            // 
            // picIcon
            // 
            picIcon.BackColor = Color.Transparent;
            picIcon.Image = Properties.Resources.person;
            picIcon.Location = new Point(24, 20);
            picIcon.Margin = new Padding(3, 2, 3, 2);
            picIcon.Name = "picIcon";
            picIcon.Size = new Size(43, 37);
            picIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picIcon.TabIndex = 3;
            picIcon.TabStop = false;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = SystemColors.Control;
            pnlBody.Controls.Add(pnlAcademicCard);
            pnlBody.Controls.Add(pnlPersonalCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 62);
            pnlBody.Margin = new Padding(3, 2, 3, 2);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(704, 342);
            pnlBody.TabIndex = 1;
            // 
            // pnlAcademicCard
            // 
            pnlAcademicCard.BackColor = Color.FromArgb(42, 79, 122);
            pnlAcademicCard.Controls.Add(lblAcademicTitle);
            pnlAcademicCard.Controls.Add(lblProgram);
            pnlAcademicCard.Controls.Add(lblYearLevel);
            pnlAcademicCard.Controls.Add(lblEmail);
            pnlAcademicCard.Controls.Add(pnlProgramBox);
            pnlAcademicCard.Controls.Add(pnlYearLevelBox);
            pnlAcademicCard.Controls.Add(pnlEmailBox);
            pnlAcademicCard.Location = new Point(36, 177);
            pnlAcademicCard.Margin = new Padding(3, 2, 3, 2);
            pnlAcademicCard.Name = "pnlAcademicCard";
            pnlAcademicCard.Size = new Size(616, 152);
            pnlAcademicCard.TabIndex = 1;
            // 
            // lblAcademicTitle
            // 
            lblAcademicTitle.AutoSize = true;
            lblAcademicTitle.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAcademicTitle.ForeColor = Color.White;
            lblAcademicTitle.Location = new Point(21, 10);
            lblAcademicTitle.Name = "lblAcademicTitle";
            lblAcademicTitle.Size = new Size(251, 18);
            lblAcademicTitle.TabIndex = 0;
            lblAcademicTitle.Text = "Academic && Contact Information";
            // 
            // lblProgram
            // 
            lblProgram.AutoSize = true;
            lblProgram.Font = new Font("Century Gothic", 9F);
            lblProgram.ForeColor = Color.White;
            lblProgram.Location = new Point(21, 43);
            lblProgram.Name = "lblProgram";
            lblProgram.Size = new Size(58, 17);
            lblProgram.TabIndex = 1;
            lblProgram.Text = "Program";
            // 
            // lblYearLevel
            // 
            lblYearLevel.AutoSize = true;
            lblYearLevel.Font = new Font("Century Gothic", 9F);
            lblYearLevel.ForeColor = Color.White;
            lblYearLevel.Location = new Point(318, 43);
            lblYearLevel.Name = "lblYearLevel";
            lblYearLevel.Size = new Size(71, 17);
            lblYearLevel.TabIndex = 2;
            lblYearLevel.Text = "Year Level";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Century Gothic", 9F);
            lblEmail.ForeColor = Color.White;
            lblEmail.Location = new Point(21, 94);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(89, 17);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email Address";
            // 
            // pnlProgramBox
            // 
            pnlProgramBox.BackColor = Color.FromArgb(123, 175, 212);
            pnlProgramBox.Controls.Add(pnlProgramField);
            pnlProgramBox.Location = new Point(21, 58);
            pnlProgramBox.Margin = new Padding(3, 2, 3, 2);
            pnlProgramBox.Name = "pnlProgramBox";
            pnlProgramBox.Padding = new Padding(1);
            pnlProgramBox.Size = new Size(276, 26);
            pnlProgramBox.TabIndex = 0;
            // 
            // pnlProgramField
            // 
            pnlProgramField.BackColor = Color.FromArgb(42, 79, 122);
            pnlProgramField.Controls.Add(txtProgram);
            pnlProgramField.Dock = DockStyle.Fill;
            pnlProgramField.Location = new Point(1, 1);
            pnlProgramField.Margin = new Padding(3, 2, 3, 2);
            pnlProgramField.Name = "pnlProgramField";
            pnlProgramField.Padding = new Padding(9, 4, 9, 0);
            pnlProgramField.Size = new Size(274, 24);
            pnlProgramField.TabIndex = 0;
            // 
            // txtProgram
            // 
            txtProgram.BackColor = Color.FromArgb(42, 79, 122);
            txtProgram.BorderStyle = BorderStyle.None;
            txtProgram.Dock = DockStyle.Fill;
            txtProgram.Font = new Font("Century Gothic", 9F);
            txtProgram.ForeColor = Color.White;
            txtProgram.Location = new Point(9, 4);
            txtProgram.Margin = new Padding(3, 2, 3, 2);
            txtProgram.Name = "txtProgram";
            txtProgram.PlaceholderText = "e.g., BS Information Technology";
            txtProgram.Size = new Size(256, 15);
            txtProgram.TabIndex = 0;
            // 
            // pnlYearLevelBox
            // 
            pnlYearLevelBox.BackColor = Color.FromArgb(123, 175, 212);
            pnlYearLevelBox.Controls.Add(pnlYearLevelField);
            pnlYearLevelBox.Location = new Point(318, 58);
            pnlYearLevelBox.Margin = new Padding(3, 2, 3, 2);
            pnlYearLevelBox.Name = "pnlYearLevelBox";
            pnlYearLevelBox.Padding = new Padding(1);
            pnlYearLevelBox.Size = new Size(276, 26);
            pnlYearLevelBox.TabIndex = 1;
            // 
            // pnlYearLevelField
            // 
            pnlYearLevelField.BackColor = Color.FromArgb(42, 79, 122);
            pnlYearLevelField.Controls.Add(cboYearLevel);
            pnlYearLevelField.Dock = DockStyle.Fill;
            pnlYearLevelField.Location = new Point(1, 1);
            pnlYearLevelField.Margin = new Padding(3, 2, 3, 2);
            pnlYearLevelField.Name = "pnlYearLevelField";
            pnlYearLevelField.Padding = new Padding(5, 2, 5, 0);
            pnlYearLevelField.Size = new Size(274, 24);
            pnlYearLevelField.TabIndex = 0;
            // 
            // cboYearLevel
            // 
            cboYearLevel.BackColor = Color.FromArgb(42, 79, 122);
            cboYearLevel.Dock = DockStyle.Fill;
            cboYearLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cboYearLevel.FlatStyle = FlatStyle.Flat;
            cboYearLevel.Font = new Font("Century Gothic", 9F);
            cboYearLevel.ForeColor = Color.White;
            cboYearLevel.FormattingEnabled = true;
            cboYearLevel.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year", "5th Year", "6th Year" });
            cboYearLevel.Location = new Point(5, 2);
            cboYearLevel.Margin = new Padding(3, 2, 3, 2);
            cboYearLevel.Name = "cboYearLevel";
            cboYearLevel.Size = new Size(264, 25);
            cboYearLevel.TabIndex = 0;
            // 
            // pnlEmailBox
            // 
            pnlEmailBox.BackColor = Color.FromArgb(123, 175, 212);
            pnlEmailBox.Controls.Add(pnlEmailField);
            pnlEmailBox.Location = new Point(21, 110);
            pnlEmailBox.Margin = new Padding(3, 2, 3, 2);
            pnlEmailBox.Name = "pnlEmailBox";
            pnlEmailBox.Padding = new Padding(1);
            pnlEmailBox.Size = new Size(573, 26);
            pnlEmailBox.TabIndex = 2;
            // 
            // pnlEmailField
            // 
            pnlEmailField.BackColor = Color.FromArgb(42, 79, 122);
            pnlEmailField.Controls.Add(txtEmail);
            pnlEmailField.Dock = DockStyle.Fill;
            pnlEmailField.Location = new Point(1, 1);
            pnlEmailField.Margin = new Padding(3, 2, 3, 2);
            pnlEmailField.Name = "pnlEmailField";
            pnlEmailField.Padding = new Padding(9, 4, 9, 0);
            pnlEmailField.Size = new Size(571, 24);
            pnlEmailField.TabIndex = 0;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(42, 79, 122);
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Font = new Font("Century Gothic", 9F);
            txtEmail.ForeColor = Color.White;
            txtEmail.Location = new Point(9, 4);
            txtEmail.Margin = new Padding(3, 2, 3, 2);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "e.g., juan.delacruz@email.com";
            txtEmail.Size = new Size(553, 15);
            txtEmail.TabIndex = 0;
            // 
            // pnlPersonalCard
            // 
            pnlPersonalCard.BackColor = Color.FromArgb(15, 40, 84);
            pnlPersonalCard.Controls.Add(lblPersonalTitle);
            pnlPersonalCard.Controls.Add(lblStudentId);
            pnlPersonalCard.Controls.Add(lblBirthDate);
            pnlPersonalCard.Controls.Add(lblFirstName);
            pnlPersonalCard.Controls.Add(lblLastName);
            pnlPersonalCard.Controls.Add(pnlStudentIdBox);
            pnlPersonalCard.Controls.Add(pnlBirthDateBox);
            pnlPersonalCard.Controls.Add(pnlFirstNameBox);
            pnlPersonalCard.Controls.Add(pnlLastNameBox);
            pnlPersonalCard.Location = new Point(36, 13);
            pnlPersonalCard.Margin = new Padding(3, 2, 3, 2);
            pnlPersonalCard.Name = "pnlPersonalCard";
            pnlPersonalCard.Size = new Size(616, 152);
            pnlPersonalCard.TabIndex = 0;
            // 
            // lblPersonalTitle
            // 
            lblPersonalTitle.AutoSize = true;
            lblPersonalTitle.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPersonalTitle.ForeColor = Color.White;
            lblPersonalTitle.Location = new Point(22, 13);
            lblPersonalTitle.Name = "lblPersonalTitle";
            lblPersonalTitle.Size = new Size(157, 18);
            lblPersonalTitle.TabIndex = 0;
            lblPersonalTitle.Text = "Personal Information";
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.Font = new Font("Century Gothic", 9F);
            lblStudentId.ForeColor = Color.White;
            lblStudentId.Location = new Point(21, 42);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(70, 17);
            lblStudentId.TabIndex = 1;
            lblStudentId.Text = "Student ID";
            // 
            // lblBirthDate
            // 
            lblBirthDate.AutoSize = true;
            lblBirthDate.Font = new Font("Century Gothic", 9F);
            lblBirthDate.ForeColor = Color.White;
            lblBirthDate.Location = new Point(318, 42);
            lblBirthDate.Name = "lblBirthDate";
            lblBirthDate.Size = new Size(82, 17);
            lblBirthDate.TabIndex = 2;
            lblBirthDate.Text = "Date of Birth";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Century Gothic", 9F);
            lblFirstName.ForeColor = Color.White;
            lblFirstName.Location = new Point(21, 94);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(70, 17);
            lblFirstName.TabIndex = 3;
            lblFirstName.Text = "First Name";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Century Gothic", 9F);
            lblLastName.ForeColor = Color.White;
            lblLastName.Location = new Point(318, 94);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(71, 17);
            lblLastName.TabIndex = 4;
            lblLastName.Text = "Last Name";
            // 
            // pnlStudentIdBox
            // 
            pnlStudentIdBox.BackColor = Color.FromArgb(123, 175, 212);
            pnlStudentIdBox.Controls.Add(pnlStudentIdField);
            pnlStudentIdBox.Location = new Point(21, 58);
            pnlStudentIdBox.Margin = new Padding(3, 2, 3, 2);
            pnlStudentIdBox.Name = "pnlStudentIdBox";
            pnlStudentIdBox.Padding = new Padding(1);
            pnlStudentIdBox.Size = new Size(276, 26);
            pnlStudentIdBox.TabIndex = 0;
            // 
            // pnlStudentIdField
            // 
            pnlStudentIdField.BackColor = Color.FromArgb(15, 40, 84);
            pnlStudentIdField.Controls.Add(mtxtStudentId);
            pnlStudentIdField.Dock = DockStyle.Fill;
            pnlStudentIdField.Location = new Point(1, 1);
            pnlStudentIdField.Margin = new Padding(3, 2, 3, 2);
            pnlStudentIdField.Name = "pnlStudentIdField";
            pnlStudentIdField.Padding = new Padding(9, 4, 9, 0);
            pnlStudentIdField.Size = new Size(274, 24);
            pnlStudentIdField.TabIndex = 0;
            // 
            // mtxtStudentId
            // 
            mtxtStudentId.BackColor = Color.FromArgb(15, 40, 84);
            mtxtStudentId.BorderStyle = BorderStyle.None;
            mtxtStudentId.Dock = DockStyle.Fill;
            mtxtStudentId.Font = new Font("Segoe UI", 10.5F);
            mtxtStudentId.ForeColor = Color.White;
            mtxtStudentId.Location = new Point(9, 4);
            mtxtStudentId.Margin = new Padding(3, 2, 3, 2);
            mtxtStudentId.Mask = "0000-00000";
            mtxtStudentId.Name = "mtxtStudentId";
            mtxtStudentId.Size = new Size(256, 19);
            mtxtStudentId.TabIndex = 0;
            // 
            // pnlBirthDateBox
            // 
            pnlBirthDateBox.BackColor = Color.FromArgb(123, 175, 212);
            pnlBirthDateBox.Controls.Add(pnlBirthDateField);
            pnlBirthDateBox.Location = new Point(318, 58);
            pnlBirthDateBox.Margin = new Padding(3, 2, 3, 2);
            pnlBirthDateBox.Name = "pnlBirthDateBox";
            pnlBirthDateBox.Padding = new Padding(1);
            pnlBirthDateBox.Size = new Size(276, 26);
            pnlBirthDateBox.TabIndex = 1;
            // 
            // pnlBirthDateField
            // 
            pnlBirthDateField.BackColor = Color.FromArgb(15, 40, 84);
            pnlBirthDateField.Controls.Add(dtpBirthDate);
            pnlBirthDateField.Dock = DockStyle.Fill;
            pnlBirthDateField.Location = new Point(1, 1);
            pnlBirthDateField.Margin = new Padding(3, 2, 3, 2);
            pnlBirthDateField.Name = "pnlBirthDateField";
            pnlBirthDateField.Padding = new Padding(5, 2, 5, 0);
            pnlBirthDateField.Size = new Size(274, 24);
            pnlBirthDateField.TabIndex = 0;
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.CalendarForeColor = Color.White;
            dtpBirthDate.CalendarMonthBackground = Color.FromArgb(15, 40, 84);
            dtpBirthDate.CalendarTitleBackColor = Color.FromArgb(15, 40, 84);
            dtpBirthDate.CalendarTitleForeColor = Color.White;
            dtpBirthDate.CalendarTrailingForeColor = Color.FromArgb(123, 175, 212);
            dtpBirthDate.Dock = DockStyle.Fill;
            dtpBirthDate.Font = new Font("Century Gothic", 9F);
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(5, 2);
            dtpBirthDate.Margin = new Padding(3, 2, 3, 2);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(264, 22);
            dtpBirthDate.TabIndex = 0;
            dtpBirthDate.Value = new DateTime(2026, 12, 2, 3, 3, 19, 0);
            // 
            // pnlFirstNameBox
            // 
            pnlFirstNameBox.BackColor = Color.FromArgb(123, 175, 212);
            pnlFirstNameBox.Controls.Add(pnlFirstNameField);
            pnlFirstNameBox.Location = new Point(21, 110);
            pnlFirstNameBox.Margin = new Padding(3, 2, 3, 2);
            pnlFirstNameBox.Name = "pnlFirstNameBox";
            pnlFirstNameBox.Padding = new Padding(1);
            pnlFirstNameBox.Size = new Size(276, 26);
            pnlFirstNameBox.TabIndex = 2;
            // 
            // pnlFirstNameField
            // 
            pnlFirstNameField.BackColor = Color.FromArgb(15, 40, 84);
            pnlFirstNameField.Controls.Add(txtFirstName);
            pnlFirstNameField.Dock = DockStyle.Fill;
            pnlFirstNameField.Location = new Point(1, 1);
            pnlFirstNameField.Margin = new Padding(3, 2, 3, 2);
            pnlFirstNameField.Name = "pnlFirstNameField";
            pnlFirstNameField.Padding = new Padding(9, 4, 9, 0);
            pnlFirstNameField.Size = new Size(274, 24);
            pnlFirstNameField.TabIndex = 0;
            // 
            // txtFirstName
            // 
            txtFirstName.BackColor = Color.FromArgb(15, 40, 84);
            txtFirstName.BorderStyle = BorderStyle.None;
            txtFirstName.Dock = DockStyle.Fill;
            txtFirstName.Font = new Font("Century Gothic", 9F);
            txtFirstName.ForeColor = Color.White;
            txtFirstName.Location = new Point(9, 4);
            txtFirstName.Margin = new Padding(3, 2, 3, 2);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PlaceholderText = "e.g., Juan";
            txtFirstName.Size = new Size(256, 15);
            txtFirstName.TabIndex = 0;
            // 
            // pnlLastNameBox
            // 
            pnlLastNameBox.BackColor = Color.FromArgb(123, 175, 212);
            pnlLastNameBox.Controls.Add(pnlLastNameField);
            pnlLastNameBox.Location = new Point(318, 110);
            pnlLastNameBox.Margin = new Padding(3, 2, 3, 2);
            pnlLastNameBox.Name = "pnlLastNameBox";
            pnlLastNameBox.Padding = new Padding(1);
            pnlLastNameBox.Size = new Size(276, 26);
            pnlLastNameBox.TabIndex = 3;
            // 
            // pnlLastNameField
            // 
            pnlLastNameField.BackColor = Color.FromArgb(15, 40, 84);
            pnlLastNameField.Controls.Add(txtLastName);
            pnlLastNameField.Dock = DockStyle.Fill;
            pnlLastNameField.Location = new Point(1, 1);
            pnlLastNameField.Margin = new Padding(3, 2, 3, 2);
            pnlLastNameField.Name = "pnlLastNameField";
            pnlLastNameField.Padding = new Padding(9, 4, 9, 0);
            pnlLastNameField.Size = new Size(274, 24);
            pnlLastNameField.TabIndex = 0;
            // 
            // txtLastName
            // 
            txtLastName.BackColor = Color.FromArgb(15, 40, 84);
            txtLastName.BorderStyle = BorderStyle.None;
            txtLastName.Dock = DockStyle.Fill;
            txtLastName.Font = new Font("Century Gothic", 9F);
            txtLastName.ForeColor = Color.White;
            txtLastName.Location = new Point(9, 4);
            txtLastName.Margin = new Padding(3, 2, 3, 2);
            txtLastName.Name = "txtLastName";
            txtLastName.PlaceholderText = "e.g., Dela Cruz";
            txtLastName.Size = new Size(256, 15);
            txtLastName.TabIndex = 0;
            // 
            // pnlFooterBorder
            // 
            pnlFooterBorder.BackColor = Color.FromArgb(214, 230, 255);
            pnlFooterBorder.Dock = DockStyle.Top;
            pnlFooterBorder.Location = new Point(0, 0);
            pnlFooterBorder.Margin = new Padding(3, 2, 3, 2);
            pnlFooterBorder.Name = "pnlFooterBorder";
            pnlFooterBorder.Size = new Size(704, 1);
            pnlFooterBorder.TabIndex = 2;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.BackColor = Color.IndianRed;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.IndianRed;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatAppearance.MouseDownBackColor = Color.FromArgb(189, 232, 245);
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(214, 230, 255);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(529, 11);
            btnClear.Margin = new Padding(3, 2, 3, 2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(122, 30);
            btnClear.TabIndex = 1;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = SystemColors.Control;
            pnlFooter.BackgroundImage = Properties.Resources.wave2;
            pnlFooter.BackgroundImageLayout = ImageLayout.Stretch;
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Controls.Add(btnClear);
            pnlFooter.Controls.Add(pnlFooterBorder);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 404);
            pnlFooter.Margin = new Padding(3, 2, 3, 2);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(704, 56);
            pnlFooter.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.BackColor = Color.FromArgb(28, 77, 189);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderColor = Color.FromArgb(28, 77, 189);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(189, 232, 245);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(214, 230, 255);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(402, 11);
            btnSave.Margin = new Padding(3, 2, 3, 2);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(122, 30);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // NewStudentControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Controls.Add(pnlFooter);
            Margin = new Padding(3, 2, 3, 2);
            Name = "NewStudentControl";
            Size = new Size(704, 460);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picIcon).EndInit();
            pnlBody.ResumeLayout(false);
            pnlAcademicCard.ResumeLayout(false);
            pnlAcademicCard.PerformLayout();
            pnlProgramBox.ResumeLayout(false);
            pnlProgramField.ResumeLayout(false);
            pnlProgramField.PerformLayout();
            pnlYearLevelBox.ResumeLayout(false);
            pnlYearLevelField.ResumeLayout(false);
            pnlEmailBox.ResumeLayout(false);
            pnlEmailField.ResumeLayout(false);
            pnlEmailField.PerformLayout();
            pnlPersonalCard.ResumeLayout(false);
            pnlPersonalCard.PerformLayout();
            pnlStudentIdBox.ResumeLayout(false);
            pnlStudentIdField.ResumeLayout(false);
            pnlStudentIdField.PerformLayout();
            pnlBirthDateBox.ResumeLayout(false);
            pnlBirthDateField.ResumeLayout(false);
            pnlFirstNameBox.ResumeLayout(false);
            pnlFirstNameField.ResumeLayout(false);
            pnlFirstNameField.PerformLayout();
            pnlLastNameBox.ResumeLayout(false);
            pnlLastNameField.ResumeLayout(false);
            pnlLastNameField.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        // Header
        private Panel pnlHeader;
        private Panel pnlHeaderAccent;
        private PictureBox picIcon;
        private Label lblTitle;

        // Body + cards
        private Panel pnlBody;
        private Panel pnlPersonalCard;
        private Label lblPersonalTitle;
        private Panel pnlAcademicCard;
        private Label lblAcademicTitle;

        // StudentId
        private Label lblStudentId;
        private Panel pnlStudentIdBox;
        private Panel pnlStudentIdField;
        private MaskedTextBox mtxtStudentId;

        // BirthDate
        private Label lblBirthDate;
        private Panel pnlBirthDateBox;
        private Panel pnlBirthDateField;
        private DateTimePicker dtpBirthDate;

        // FirstName
        private Label lblFirstName;
        private Panel pnlFirstNameBox;
        private Panel pnlFirstNameField;
        private TextBox txtFirstName;

        // LastName
        private Label lblLastName;
        private Panel pnlLastNameBox;
        private Panel pnlLastNameField;
        private TextBox txtLastName;

        // Program
        private Label lblProgram;
        private Panel pnlProgramBox;
        private Panel pnlProgramField;
        private TextBox txtProgram;

        // YearLevel
        private Label lblYearLevel;
        private Panel pnlYearLevelBox;
        private Panel pnlYearLevelField;
        private ComboBox cboYearLevel;

        // Email
        private Label lblEmail;
        private Panel pnlEmailBox;
        private Panel pnlEmailField;
        private TextBox txtEmail;

        // Footer
        private Panel pnlFooterBorder;
        private Button btnClear;
        private Panel pnlFooter;
        private Button btnSave;
    }
}