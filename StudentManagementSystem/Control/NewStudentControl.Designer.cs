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
            pnlContactCard = new Panel();
            lblContactTitle = new Label();
            lblContact = new Label();
            pnlContactBox = new Panel();
            pnlContactField = new Panel();
            txtContact = new TextBox();
            lblAddress = new Label();
            pnlAddressBox = new Panel();
            pnlAddressField = new Panel();
            txtAddress = new TextBox();
            pnlPersonalCard = new Panel();
            lblPersonalTitle = new Label();
            lblStudentId = new Label();
            pnlStudentIdBox = new Panel();
            pnlStudentIdField = new Panel();
            mtxtStudentId = new MaskedTextBox();
            lblBirthDate = new Label();
            pnlBirthDateBox = new Panel();
            pnlBirthDateField = new Panel();
            dtpBirthDate = new DateTimePicker();
            lblFirstName = new Label();
            pnlFirstNameBox = new Panel();
            pnlFirstNameField = new Panel();
            txtFirstName = new TextBox();
            lblMiddleName = new Label();
            pnlMiddleNameBox = new Panel();
            pnlMiddleNameField = new Panel();
            txtMiddleName = new TextBox();
            lblLastName = new Label();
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
            pnlContactCard.SuspendLayout();
            pnlContactBox.SuspendLayout();
            pnlContactField.SuspendLayout();
            pnlAddressBox.SuspendLayout();
            pnlAddressField.SuspendLayout();
            pnlPersonalCard.SuspendLayout();
            pnlStudentIdBox.SuspendLayout();
            pnlStudentIdField.SuspendLayout();
            pnlBirthDateBox.SuspendLayout();
            pnlBirthDateField.SuspendLayout();
            pnlFirstNameBox.SuspendLayout();
            pnlFirstNameField.SuspendLayout();
            pnlMiddleNameBox.SuspendLayout();
            pnlMiddleNameField.SuspendLayout();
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
            pnlBody.Controls.Add(pnlContactCard);
            pnlBody.Controls.Add(pnlPersonalCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 62);
            pnlBody.Margin = new Padding(3, 2, 3, 2);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(704, 342);
            pnlBody.TabIndex = 1;
            // 
            // pnlContactCard
            // 
            pnlContactCard.BackColor = Color.FromArgb(42, 79, 122);
            pnlContactCard.Controls.Add(lblContactTitle);
            pnlContactCard.Controls.Add(lblContact);
            pnlContactCard.Controls.Add(pnlContactBox);
            pnlContactCard.Controls.Add(lblAddress);
            pnlContactCard.Controls.Add(pnlAddressBox);
            pnlContactCard.Location = new Point(36, 205);
            pnlContactCard.Margin = new Padding(3, 2, 3, 2);
            pnlContactCard.Name = "pnlContactCard";
            pnlContactCard.Size = new Size(616, 106);
            pnlContactCard.TabIndex = 1;
            // 
            // lblContactTitle
            // 
            lblContactTitle.AutoSize = true;
            lblContactTitle.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContactTitle.ForeColor = Color.White;
            lblContactTitle.Location = new Point(21, 10);
            lblContactTitle.Name = "lblContactTitle";
            lblContactTitle.Size = new Size(154, 18);
            lblContactTitle.TabIndex = 1;
            lblContactTitle.Text = "Contact Information";
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            lblContact.ForeColor = Color.White;
            lblContact.Location = new Point(21, 43);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(149, 16);
            lblContact.TabIndex = 2;
            lblContact.Text = "Contact Number / Email ";
            // 
            // pnlContactBox
            // 
            pnlContactBox.BackColor = Color.FromArgb(123, 175, 212);
            pnlContactBox.Controls.Add(pnlContactField);
            pnlContactBox.Location = new Point(21, 58);
            pnlContactBox.Margin = new Padding(3, 2, 3, 2);
            pnlContactBox.Name = "pnlContactBox";
            pnlContactBox.Padding = new Padding(1);
            pnlContactBox.Size = new Size(276, 26);
            pnlContactBox.TabIndex = 0;
            // 
            // pnlContactField
            // 
            pnlContactField.BackColor = Color.FromArgb(42, 79, 122);
            pnlContactField.Controls.Add(txtContact);
            pnlContactField.Dock = DockStyle.Fill;
            pnlContactField.Location = new Point(1, 1);
            pnlContactField.Margin = new Padding(3, 2, 3, 2);
            pnlContactField.Name = "pnlContactField";
            pnlContactField.Padding = new Padding(9, 4, 9, 0);
            pnlContactField.Size = new Size(274, 24);
            pnlContactField.TabIndex = 0;
            // 
            // txtContact
            // 
            txtContact.BackColor = Color.FromArgb(42, 79, 122);
            txtContact.BorderStyle = BorderStyle.None;
            txtContact.Dock = DockStyle.Fill;
            txtContact.Font = new Font("Century Gothic", 9F);
            txtContact.ForeColor = Color.FromArgb(15, 40, 84);
            txtContact.Location = new Point(9, 4);
            txtContact.Margin = new Padding(3, 2, 3, 2);
            txtContact.Name = "txtContact";
            txtContact.PlaceholderText = "09XX-XXX-XXXX or email";
            txtContact.Size = new Size(256, 15);
            txtContact.TabIndex = 0;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            lblAddress.ForeColor = Color.White;
            lblAddress.Location = new Point(318, 43);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(95, 16);
            lblAddress.TabIndex = 3;
            lblAddress.Text = "Home Address ";
            // 
            // pnlAddressBox
            // 
            pnlAddressBox.BackColor = Color.FromArgb(123, 175, 212);
            pnlAddressBox.Controls.Add(pnlAddressField);
            pnlAddressBox.Location = new Point(318, 58);
            pnlAddressBox.Margin = new Padding(3, 2, 3, 2);
            pnlAddressBox.Name = "pnlAddressBox";
            pnlAddressBox.Padding = new Padding(1);
            pnlAddressBox.Size = new Size(276, 26);
            pnlAddressBox.TabIndex = 1;
            // 
            // pnlAddressField
            // 
            pnlAddressField.BackColor = Color.FromArgb(42, 79, 122);
            pnlAddressField.Controls.Add(txtAddress);
            pnlAddressField.Dock = DockStyle.Fill;
            pnlAddressField.Location = new Point(1, 1);
            pnlAddressField.Margin = new Padding(3, 2, 3, 2);
            pnlAddressField.Name = "pnlAddressField";
            pnlAddressField.Padding = new Padding(9, 4, 9, 0);
            pnlAddressField.Size = new Size(274, 24);
            pnlAddressField.TabIndex = 0;
            // 
            // txtAddress
            // 
            txtAddress.BackColor = Color.FromArgb(42, 79, 122);
            txtAddress.BorderStyle = BorderStyle.None;
            txtAddress.Dock = DockStyle.Fill;
            txtAddress.Font = new Font("Century Gothic", 9F);
            txtAddress.ForeColor = Color.FromArgb(15, 40, 84);
            txtAddress.Location = new Point(9, 4);
            txtAddress.Margin = new Padding(3, 2, 3, 2);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "Street, Barangay, City";
            txtAddress.Size = new Size(256, 15);
            txtAddress.TabIndex = 0;
            // 
            // pnlPersonalCard
            // 
            pnlPersonalCard.BackColor = Color.FromArgb(15, 40, 84);
            pnlPersonalCard.Controls.Add(lblPersonalTitle);
            pnlPersonalCard.Controls.Add(lblStudentId);
            pnlPersonalCard.Controls.Add(pnlStudentIdBox);
            pnlPersonalCard.Controls.Add(lblBirthDate);
            pnlPersonalCard.Controls.Add(pnlBirthDateBox);
            pnlPersonalCard.Controls.Add(lblFirstName);
            pnlPersonalCard.Controls.Add(pnlFirstNameBox);
            pnlPersonalCard.Controls.Add(lblMiddleName);
            pnlPersonalCard.Controls.Add(pnlMiddleNameBox);
            pnlPersonalCard.Controls.Add(lblLastName);
            pnlPersonalCard.Controls.Add(pnlLastNameBox);
            pnlPersonalCard.Location = new Point(36, 13);
            pnlPersonalCard.Margin = new Padding(3, 2, 3, 2);
            pnlPersonalCard.Name = "pnlPersonalCard";
            pnlPersonalCard.Size = new Size(616, 188);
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
            lblPersonalTitle.TabIndex = 1;
            lblPersonalTitle.Text = "Personal Information";
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.Font = new Font("Century Gothic", 9F);
            lblStudentId.ForeColor = Color.White;
            lblStudentId.Location = new Point(21, 42);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(73, 17);
            lblStudentId.TabIndex = 2;
            lblStudentId.Text = "Student ID ";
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
            pnlStudentIdField.Font = new Font("Century Gothic", 9F);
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
            // lblBirthDate
            // 
            lblBirthDate.AutoSize = true;
            lblBirthDate.Font = new Font("Century Gothic", 9F);
            lblBirthDate.ForeColor = Color.White;
            lblBirthDate.Location = new Point(318, 42);
            lblBirthDate.Name = "lblBirthDate";
            lblBirthDate.Size = new Size(85, 17);
            lblBirthDate.TabIndex = 3;
            lblBirthDate.Text = "Date of Birth ";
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
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Century Gothic", 9F);
            lblFirstName.ForeColor = Color.White;
            lblFirstName.Location = new Point(21, 94);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(73, 17);
            lblFirstName.TabIndex = 4;
            lblFirstName.Text = "First Name ";
            // 
            // pnlFirstNameBox
            // 
            pnlFirstNameBox.BackColor = Color.FromArgb(123, 175, 212);
            pnlFirstNameBox.Controls.Add(pnlFirstNameField);
            pnlFirstNameBox.Location = new Point(21, 110);
            pnlFirstNameBox.Margin = new Padding(3, 2, 3, 2);
            pnlFirstNameBox.Name = "pnlFirstNameBox";
            pnlFirstNameBox.Padding = new Padding(1);
            pnlFirstNameBox.Size = new Size(177, 26);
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
            pnlFirstNameField.Size = new Size(175, 24);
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
            txtFirstName.Size = new Size(157, 15);
            txtFirstName.TabIndex = 0;
            // 
            // lblMiddleName
            // 
            lblMiddleName.AutoSize = true;
            lblMiddleName.Font = new Font("Century Gothic", 9F);
            lblMiddleName.ForeColor = Color.White;
            lblMiddleName.Location = new Point(220, 94);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Size = new Size(88, 17);
            lblMiddleName.TabIndex = 5;
            lblMiddleName.Text = "Middle Name";
            // 
            // pnlMiddleNameBox
            // 
            pnlMiddleNameBox.BackColor = Color.FromArgb(123, 175, 212);
            pnlMiddleNameBox.Controls.Add(pnlMiddleNameField);
            pnlMiddleNameBox.Location = new Point(220, 110);
            pnlMiddleNameBox.Margin = new Padding(3, 2, 3, 2);
            pnlMiddleNameBox.Name = "pnlMiddleNameBox";
            pnlMiddleNameBox.Padding = new Padding(1);
            pnlMiddleNameBox.Size = new Size(177, 26);
            pnlMiddleNameBox.TabIndex = 3;
            // 
            // pnlMiddleNameField
            // 
            pnlMiddleNameField.BackColor = Color.FromArgb(15, 40, 84);
            pnlMiddleNameField.Controls.Add(txtMiddleName);
            pnlMiddleNameField.Dock = DockStyle.Fill;
            pnlMiddleNameField.Location = new Point(1, 1);
            pnlMiddleNameField.Margin = new Padding(3, 2, 3, 2);
            pnlMiddleNameField.Name = "pnlMiddleNameField";
            pnlMiddleNameField.Padding = new Padding(9, 4, 9, 0);
            pnlMiddleNameField.Size = new Size(175, 24);
            pnlMiddleNameField.TabIndex = 0;
            // 
            // txtMiddleName
            // 
            txtMiddleName.BackColor = Color.FromArgb(15, 40, 84);
            txtMiddleName.BorderStyle = BorderStyle.None;
            txtMiddleName.Dock = DockStyle.Fill;
            txtMiddleName.Font = new Font("Century Gothic", 9F);
            txtMiddleName.ForeColor = Color.White;
            txtMiddleName.Location = new Point(9, 4);
            txtMiddleName.Margin = new Padding(3, 2, 3, 2);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.PlaceholderText = "Optional";
            txtMiddleName.Size = new Size(157, 15);
            txtMiddleName.TabIndex = 0;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Century Gothic", 9F);
            lblLastName.ForeColor = Color.White;
            lblLastName.Location = new Point(418, 94);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(74, 17);
            lblLastName.TabIndex = 6;
            lblLastName.Text = "Last Name ";
            // 
            // pnlLastNameBox
            // 
            pnlLastNameBox.BackColor = Color.FromArgb(123, 175, 212);
            pnlLastNameBox.Controls.Add(pnlLastNameField);
            pnlLastNameBox.Location = new Point(418, 110);
            pnlLastNameBox.Margin = new Padding(3, 2, 3, 2);
            pnlLastNameBox.Name = "pnlLastNameBox";
            pnlLastNameBox.Padding = new Padding(1);
            pnlLastNameBox.Size = new Size(177, 26);
            pnlLastNameBox.TabIndex = 4;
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
            pnlLastNameField.Size = new Size(175, 24);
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
            txtLastName.Size = new Size(157, 15);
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
            pnlFooterBorder.TabIndex = 3;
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
            btnClear.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(529, 11);
            btnClear.Margin = new Padding(3, 2, 3, 2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(122, 30);
            btnClear.TabIndex = 0;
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
            btnSave.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(402, 11);
            btnSave.Margin = new Padding(3, 2, 3, 2);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(122, 30);
            btnSave.TabIndex = 4;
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
            pnlContactCard.ResumeLayout(false);
            pnlContactCard.PerformLayout();
            pnlContactBox.ResumeLayout(false);
            pnlContactField.ResumeLayout(false);
            pnlContactField.PerformLayout();
            pnlAddressBox.ResumeLayout(false);
            pnlAddressField.ResumeLayout(false);
            pnlAddressField.PerformLayout();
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
            pnlMiddleNameBox.ResumeLayout(false);
            pnlMiddleNameField.ResumeLayout(false);
            pnlMiddleNameField.PerformLayout();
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
        private Panel pnlContactCard;
        private Label lblContactTitle;

        // Student ID
        private Label lblStudentId;
        private Panel pnlStudentIdBox;
        private Panel pnlStudentIdField;
        private MaskedTextBox mtxtStudentId;

        // Birth date
        private Label lblBirthDate;
        private Panel pnlBirthDateBox;
        private Panel pnlBirthDateField;
        private DateTimePicker dtpBirthDate;

        // First name
        private Label lblFirstName;
        private Panel pnlFirstNameBox;
        private Panel pnlFirstNameField;
        private TextBox txtFirstName;

        // Middle name
        private Label lblMiddleName;
        private Panel pnlMiddleNameBox;
        private Panel pnlMiddleNameField;
        private TextBox txtMiddleName;

        // Last name
        private Label lblLastName;
        private Panel pnlLastNameBox;
        private Panel pnlLastNameField;
        private TextBox txtLastName;

        // Contact
        private Label lblContact;
        private Panel pnlContactBox;
        private Panel pnlContactField;
        private TextBox txtContact;

        // Address
        private Label lblAddress;
        private Panel pnlAddressBox;
        private Panel pnlAddressField;
        private TextBox txtAddress;
        private Panel pnlFooterBorder;
        private Button btnClear;
        private Panel pnlFooter;
        private Button btnSave;
    }
}