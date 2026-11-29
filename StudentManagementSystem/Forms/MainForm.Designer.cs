namespace StudentManagementSystem.Forms
{
    partial class MainForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel2 = new Panel();
            panel6 = new Panel();
            panel5 = new Panel();
            label2 = new Label();
            filterText = new TextBox();
            LogoutBtn = new Button();
            userManageBtn = new Button();
            enrollBtn = new Button();
            courseBtn = new Button();
            studentBtn = new Button();
            addStudentBtn = new Button();
            panel3 = new Panel();
            panel1 = new Panel();
            panel4 = new Panel();
            pictureBox1 = new PictureBox();
            Home = new Label();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(15, 40, 84);
            panel2.Controls.Add(panel6);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(filterText);
            panel2.Controls.Add(LogoutBtn);
            panel2.Controls.Add(userManageBtn);
            panel2.Controls.Add(enrollBtn);
            panel2.Controls.Add(courseBtn);
            panel2.Controls.Add(studentBtn);
            panel2.Controls.Add(addStudentBtn);
            panel2.Location = new Point(1, -3);
            panel2.Name = "panel2";
            panel2.Size = new Size(325, 661);
            panel2.TabIndex = 2;
            panel2.Paint += panel2_Paint;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(212, 212, 212);
            panel6.Location = new Point(13, 501);
            panel6.Name = "panel6";
            panel6.Size = new Size(280, 1);
            panel6.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(212, 212, 212);
            panel5.Location = new Point(13, 167);
            panel5.Name = "panel5";
            panel5.Size = new Size(280, 1);
            panel5.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(107, 103, 103);
            label2.Location = new Point(21, 193);
            label2.Name = "label2";
            label2.Size = new Size(71, 18);
            label2.TabIndex = 8;
            label2.Text = "Modules";
            // 
            // filterText
            // 
            filterText.Cursor = Cursors.Hand;
            filterText.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            filterText.ForeColor = Color.FromArgb(19, 99, 212);
            filterText.Location = new Point(18, 97);
            filterText.Multiline = true;
            filterText.Name = "filterText";
            filterText.PlaceholderText = "Search";
            filterText.Size = new Size(271, 44);
            filterText.TabIndex = 7;
            // 
            // LogoutBtn
            // 
            LogoutBtn.BackColor = Color.IndianRed;
            LogoutBtn.Cursor = Cursors.Hand;
            LogoutBtn.FlatAppearance.BorderColor = Color.Red;
            LogoutBtn.FlatAppearance.BorderSize = 0;
            LogoutBtn.FlatStyle = FlatStyle.Flat;
            LogoutBtn.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            LogoutBtn.ForeColor = Color.White;
            LogoutBtn.ImageAlign = ContentAlignment.MiddleLeft;
            LogoutBtn.Location = new Point(17, 561);
            LogoutBtn.Name = "LogoutBtn";
            LogoutBtn.Size = new Size(272, 52);
            LogoutBtn.TabIndex = 6;
            LogoutBtn.Text = "Log Out";
            LogoutBtn.UseVisualStyleBackColor = false;
            LogoutBtn.Click += LogoutBtn_Click;
            // 
            // userManageBtn
            // 
            userManageBtn.BackColor = Color.RoyalBlue;
            userManageBtn.Cursor = Cursors.Hand;
            userManageBtn.FlatAppearance.BorderSize = 0;
            userManageBtn.FlatStyle = FlatStyle.Flat;
            userManageBtn.Font = new Font("Century Gothic", 11.25F);
            userManageBtn.ForeColor = Color.White;
            userManageBtn.Image = Properties.Resources.white_groups;
            userManageBtn.ImageAlign = ContentAlignment.MiddleLeft;
            userManageBtn.Location = new Point(17, 408);
            userManageBtn.Name = "userManageBtn";
            userManageBtn.Size = new Size(272, 48);
            userManageBtn.TabIndex = 5;
            userManageBtn.Text = "User Management";
            userManageBtn.UseVisualStyleBackColor = false;
            // 
            // enrollBtn
            // 
            enrollBtn.BackColor = Color.RoyalBlue;
            enrollBtn.Cursor = Cursors.Hand;
            enrollBtn.FlatAppearance.BorderSize = 0;
            enrollBtn.FlatStyle = FlatStyle.Flat;
            enrollBtn.Font = new Font("Century Gothic", 11.25F);
            enrollBtn.ForeColor = Color.White;
            enrollBtn.Image = Properties.Resources.white_list;
            enrollBtn.ImageAlign = ContentAlignment.MiddleLeft;
            enrollBtn.Location = new Point(17, 350);
            enrollBtn.Name = "enrollBtn";
            enrollBtn.Size = new Size(272, 52);
            enrollBtn.TabIndex = 4;
            enrollBtn.Text = "Enrollments";
            enrollBtn.UseVisualStyleBackColor = false;
            // 
            // courseBtn
            // 
            courseBtn.BackColor = Color.RoyalBlue;
            courseBtn.Cursor = Cursors.Hand;
            courseBtn.FlatAppearance.BorderSize = 0;
            courseBtn.FlatStyle = FlatStyle.Flat;
            courseBtn.Font = new Font("Century Gothic", 11.25F);
            courseBtn.ForeColor = Color.White;
            courseBtn.Image = Properties.Resources.white_book;
            courseBtn.ImageAlign = ContentAlignment.MiddleLeft;
            courseBtn.Location = new Point(17, 297);
            courseBtn.Name = "courseBtn";
            courseBtn.Size = new Size(272, 47);
            courseBtn.TabIndex = 3;
            courseBtn.Text = "Courses";
            courseBtn.UseVisualStyleBackColor = false;
            // 
            // studentBtn
            // 
            studentBtn.BackColor = Color.RoyalBlue;
            studentBtn.Cursor = Cursors.Hand;
            studentBtn.FlatAppearance.BorderSize = 0;
            studentBtn.FlatStyle = FlatStyle.Flat;
            studentBtn.Font = new Font("Century Gothic", 11.25F);
            studentBtn.ForeColor = Color.White;
            studentBtn.Image = Properties.Resources.white_groups;
            studentBtn.ImageAlign = ContentAlignment.MiddleLeft;
            studentBtn.Location = new Point(17, 244);
            studentBtn.Name = "studentBtn";
            studentBtn.Size = new Size(272, 47);
            studentBtn.TabIndex = 2;
            studentBtn.Text = "Student";
            studentBtn.UseVisualStyleBackColor = false;
            // 
            // addStudentBtn
            // 
            addStudentBtn.BackColor = Color.FromArgb(19, 99, 212);
            addStudentBtn.Cursor = Cursors.Hand;
            addStudentBtn.FlatStyle = FlatStyle.Flat;
            addStudentBtn.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addStudentBtn.ForeColor = Color.White;
            addStudentBtn.Image = Properties.Resources.white_add;
            addStudentBtn.ImageAlign = ContentAlignment.MiddleLeft;
            addStudentBtn.Location = new Point(17, 28);
            addStudentBtn.Name = "addStudentBtn";
            addStudentBtn.Size = new Size(272, 51);
            addStudentBtn.TabIndex = 1;
            addStudentBtn.Text = "New Student";
            addStudentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            addStudentBtn.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.InactiveBorder;
            panel3.Controls.Add(Home);
            panel3.Controls.Add(pictureBox1);
            panel3.Controls.Add(panel4);
            panel3.Location = new Point(334, 81);
            panel3.Name = "panel3";
            panel3.Size = new Size(804, 547);
            panel3.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Location = new Point(296, -3);
            panel1.Name = "panel1";
            panel1.Size = new Size(900, 78);
            panel1.TabIndex = 3;
            // 
            // panel4
            // 
            panel4.BackColor = Color.RoyalBlue;
            panel4.Location = new Point(24, 87);
            panel4.Name = "panel4";
            panel4.Size = new Size(755, 442);
            panel4.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(19, 99, 212);
            pictureBox1.Image = Properties.Resources.white_home;
            pictureBox1.Location = new Point(23, 13);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(49, 49);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // Home
            // 
            Home.AutoSize = true;
            Home.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Home.Location = new Point(78, 27);
            Home.Name = "Home";
            Home.RightToLeft = RightToLeft.Yes;
            Home.Size = new Size(65, 23);
            Home.TabIndex = 1;
            Home.Text = "Home";
            Home.Click += Home_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(222, 222, 222);
            ClientSize = new Size(1150, 640);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Panel panel5;
        private Panel panel3;
        private Panel panel4;
        private Button LogoutBtn;
        private Button userManageBtn;
        private Button enrollBtn;
        private Button courseBtn;
        private Button studentBtn;
        private Button addStudentBtn;
        private Label label2;
        private TextBox filterText;
        private Label Home;
        private PictureBox pictureBox1;
        private Panel panel6;
        private Panel panel1;
    }
}