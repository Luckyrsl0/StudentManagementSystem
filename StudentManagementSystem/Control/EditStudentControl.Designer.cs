namespace StudentManagementSystem.Control
{
    partial class EditStudentControl
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.lblId = new System.Windows.Forms.Label();
            this.txtStudentId = new System.Windows.Forms.TextBox();
            this.lblFirst = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLast = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblBirth = new System.Windows.Forms.Label();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.lblProgram = new System.Windows.Forms.Label();
            this.txtProgram = new System.Windows.Forms.TextBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.numYearLevel = new System.Windows.Forms.NumericUpDown();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numYearLevel)).BeginInit();
            this.SuspendLayout();
            // 
            // lblId
            // 
            this.lblId.Location = new System.Drawing.Point(20, 20);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(100, 23);
            this.lblId.TabIndex = 0;
            this.lblId.Text = "Student ID:";
            this.lblId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtStudentId
            // 
            this.txtStudentId.Location = new System.Drawing.Point(130, 20);
            this.txtStudentId.MaxLength = 20;
            this.txtStudentId.Name = "txtStudentId";
            this.txtStudentId.ReadOnly = true;
            this.txtStudentId.Size = new System.Drawing.Size(240, 23);
            this.txtStudentId.TabIndex = 1;
            this.txtStudentId.TabStop = false;
            // 
            // lblFirst
            // 
            this.lblFirst.Location = new System.Drawing.Point(20, 55);
            this.lblFirst.Name = "lblFirst";
            this.lblFirst.Size = new System.Drawing.Size(100, 23);
            this.lblFirst.TabIndex = 2;
            this.lblFirst.Text = "First Name:";
            this.lblFirst.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(130, 55);
            this.txtFirstName.MaxLength = 100;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(240, 23);
            this.txtFirstName.TabIndex = 3;
            // 
            // lblLast
            // 
            this.lblLast.Location = new System.Drawing.Point(20, 90);
            this.lblLast.Name = "lblLast";
            this.lblLast.Size = new System.Drawing.Size(100, 23);
            this.lblLast.TabIndex = 4;
            this.lblLast.Text = "Last Name:";
            this.lblLast.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(130, 90);
            this.txtLastName.MaxLength = 100;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(240, 23);
            this.txtLastName.TabIndex = 5;
            // 
            // lblBirth
            // 
            this.lblBirth.Location = new System.Drawing.Point(20, 125);
            this.lblBirth.Name = "lblBirth";
            this.lblBirth.Size = new System.Drawing.Size(100, 23);
            this.lblBirth.TabIndex = 6;
            this.lblBirth.Text = "Birth Date:";
            this.lblBirth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpBirthDate
            // 
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirthDate.Location = new System.Drawing.Point(130, 125);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.Size = new System.Drawing.Size(240, 23);
            this.dtpBirthDate.TabIndex = 7;
            // 
            // lblProgram
            // 
            this.lblProgram.Location = new System.Drawing.Point(20, 160);
            this.lblProgram.Name = "lblProgram";
            this.lblProgram.Size = new System.Drawing.Size(100, 23);
            this.lblProgram.TabIndex = 8;
            this.lblProgram.Text = "Program:";
            this.lblProgram.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtProgram
            // 
            this.txtProgram.Location = new System.Drawing.Point(130, 160);
            this.txtProgram.MaxLength = 100;
            this.txtProgram.Name = "txtProgram";
            this.txtProgram.Size = new System.Drawing.Size(240, 23);
            this.txtProgram.TabIndex = 9;
            // 
            // lblYear
            // 
            this.lblYear.Location = new System.Drawing.Point(20, 195);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(100, 23);
            this.lblYear.TabIndex = 10;
            this.lblYear.Text = "Year Level:";
            this.lblYear.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numYearLevel
            // 
            this.numYearLevel.Location = new System.Drawing.Point(130, 195);
            this.numYearLevel.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numYearLevel.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numYearLevel.Name = "numYearLevel";
            this.numYearLevel.Size = new System.Drawing.Size(240, 23);
            this.numYearLevel.TabIndex = 11;
            this.numYearLevel.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblEmail
            // 
            this.lblEmail.Location = new System.Drawing.Point(20, 230);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(100, 23);
            this.lblEmail.TabIndex = 12;
            this.lblEmail.Text = "Email:";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(130, 230);
            this.txtEmail.MaxLength = 150;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(240, 23);
            this.txtEmail.TabIndex = 13;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(200, 272);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(80, 30);
            this.btnSave.TabIndex = 14;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(290, 272);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 30);
            this.btnCancel.TabIndex = 15;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // EditStudentControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.numYearLevel);
            this.Controls.Add(this.lblYear);
            this.Controls.Add(this.txtProgram);
            this.Controls.Add(this.lblProgram);
            this.Controls.Add(this.dtpBirthDate);
            this.Controls.Add(this.lblBirth);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.lblLast);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.lblFirst);
            this.Controls.Add(this.txtStudentId);
            this.Controls.Add(this.lblId);
            this.Name = "EditStudentControl";
            this.Size = new System.Drawing.Size(390, 320);
            ((System.ComponentModel.ISupportInitialize)(this.numYearLevel)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtStudentId;
        private System.Windows.Forms.Label lblFirst;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLast;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblBirth;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.Label lblProgram;
        private System.Windows.Forms.TextBox txtProgram;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.NumericUpDown numYearLevel;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}