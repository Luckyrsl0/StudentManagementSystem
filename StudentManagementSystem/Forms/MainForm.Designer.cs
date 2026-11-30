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
            leftNavPanel = new Panel();
            logo = new PictureBox();
            panel1 = new Panel();
            filterText = new TextBox();
            addBtn = new Button();
            homebtn = new Button();
            grayline1 = new Panel();
            grayline0 = new Panel();
            LogoutBtn = new Button();
            userManageBtn = new Button();
            enrollBtn = new Button();
            courseBtn = new Button();
            studentBtn = new Button();
            viewPanel = new Panel();
            pictureBox2 = new PictureBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            grayline3 = new Panel();
            Home = new Label();
            pictureBox1 = new PictureBox();
            waveDesign = new Panel();
            headerPanel = new Panel();
            leftNavPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
            viewPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // leftNavPanel
            // 
            leftNavPanel.BackColor = Color.FromArgb(15, 40, 84);
            leftNavPanel.Controls.Add(logo);
            leftNavPanel.Controls.Add(panel1);
            leftNavPanel.Controls.Add(filterText);
            leftNavPanel.Controls.Add(addBtn);
            leftNavPanel.Controls.Add(homebtn);
            leftNavPanel.Controls.Add(grayline1);
            leftNavPanel.Controls.Add(grayline0);
            leftNavPanel.Controls.Add(LogoutBtn);
            leftNavPanel.Controls.Add(userManageBtn);
            leftNavPanel.Controls.Add(enrollBtn);
            leftNavPanel.Controls.Add(courseBtn);
            leftNavPanel.Controls.Add(studentBtn);
            leftNavPanel.Location = new Point(1, -2);
            leftNavPanel.Margin = new Padding(3, 2, 3, 2);
            leftNavPanel.Name = "leftNavPanel";
            leftNavPanel.Size = new Size(284, 496);
            leftNavPanel.TabIndex = 2;
            // 
            // logo
            // 
            logo.Image = Properties.Resources.logo;
            logo.Location = new Point(21, 14);
            logo.Name = "logo";
            logo.Size = new Size(239, 90);
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.TabIndex = 11;
            logo.TabStop = false;
            // 
            // panel1
            // 
            panel1.AllowDrop = true;
            panel1.BackColor = Color.FromArgb(28, 77, 189);
            panel1.Location = new Point(22, 179);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(238, 2);
            panel1.TabIndex = 1;
            // 
            // filterText
            // 
            filterText.BackColor = Color.FromArgb(15, 40, 84);
            filterText.BorderStyle = BorderStyle.None;
            filterText.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            filterText.ForeColor = Color.White;
            filterText.Location = new Point(21, 152);
            filterText.Name = "filterText";
            filterText.PlaceholderText = "Search...";
            filterText.Size = new Size(238, 20);
            filterText.TabIndex = 10;
            // 
            // addBtn
            // 
            addBtn.BackColor = Color.FromArgb(28, 77, 189);
            addBtn.Cursor = Cursors.Hand;
            addBtn.FlatAppearance.BorderSize = 0;
            addBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(73, 136, 196);
            addBtn.FlatStyle = FlatStyle.Flat;
            addBtn.Font = new Font("Century Gothic", 11.25F);
            addBtn.ForeColor = Color.White;
            addBtn.Image = Properties.Resources.white_add;
            addBtn.ImageAlign = ContentAlignment.MiddleLeft;
            addBtn.Location = new Point(21, 109);
            addBtn.Margin = new Padding(3, 2, 3, 2);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(238, 35);
            addBtn.TabIndex = 9;
            addBtn.Text = "New Student";
            addBtn.UseVisualStyleBackColor = false;
            addBtn.Click += addBtn_Click;
            // 
            // homebtn
            // 
            homebtn.BackColor = Color.FromArgb(28, 77, 189);
            homebtn.Cursor = Cursors.Hand;
            homebtn.FlatAppearance.BorderSize = 0;
            homebtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(73, 136, 196);
            homebtn.FlatStyle = FlatStyle.Flat;
            homebtn.Font = new Font("Century Gothic", 11.25F);
            homebtn.ForeColor = Color.White;
            homebtn.Image = Properties.Resources.white_home;
            homebtn.ImageAlign = ContentAlignment.MiddleLeft;
            homebtn.Location = new Point(21, 209);
            homebtn.Margin = new Padding(3, 2, 3, 2);
            homebtn.Name = "homebtn";
            homebtn.Size = new Size(238, 35);
            homebtn.TabIndex = 8;
            homebtn.Text = "Home";
            homebtn.UseVisualStyleBackColor = false;
            homebtn.Click += homeBtn_Click;
            // 
            // grayline1
            // 
            grayline1.BackColor = Color.FromArgb(212, 212, 212);
            grayline1.Location = new Point(17, 418);
            grayline1.Margin = new Padding(3, 2, 3, 2);
            grayline1.Name = "grayline1";
            grayline1.Size = new Size(245, 1);
            grayline1.TabIndex = 1;
            // 
            // grayline0
            // 
            grayline0.AllowDrop = true;
            grayline0.BackColor = Color.FromArgb(212, 212, 212);
            grayline0.Location = new Point(17, 194);
            grayline0.Margin = new Padding(3, 2, 3, 2);
            grayline0.Name = "grayline0";
            grayline0.Size = new Size(245, 1);
            grayline0.TabIndex = 0;
            // 
            // LogoutBtn
            // 
            LogoutBtn.BackColor = Color.Transparent;
            LogoutBtn.Cursor = Cursors.Hand;
            LogoutBtn.FlatAppearance.BorderColor = Color.IndianRed;
            LogoutBtn.FlatAppearance.BorderSize = 0;
            LogoutBtn.FlatAppearance.MouseOverBackColor = Color.IndianRed;
            LogoutBtn.FlatStyle = FlatStyle.Flat;
            LogoutBtn.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            LogoutBtn.ForeColor = Color.White;
            LogoutBtn.Image = Properties.Resources.whtie_logout;
            LogoutBtn.ImageAlign = ContentAlignment.MiddleLeft;
            LogoutBtn.Location = new Point(21, 431);
            LogoutBtn.Margin = new Padding(3, 2, 3, 2);
            LogoutBtn.Name = "LogoutBtn";
            LogoutBtn.Size = new Size(238, 39);
            LogoutBtn.TabIndex = 6;
            LogoutBtn.Text = "Log Out";
            LogoutBtn.UseVisualStyleBackColor = false;
            LogoutBtn.Click += LogoutBtn_Click;
            // 
            // userManageBtn
            // 
            userManageBtn.BackColor = Color.Transparent;
            userManageBtn.Cursor = Cursors.Hand;
            userManageBtn.FlatAppearance.BorderSize = 0;
            userManageBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(73, 136, 196);
            userManageBtn.FlatStyle = FlatStyle.Flat;
            userManageBtn.Font = new Font("Century Gothic", 11.25F);
            userManageBtn.ForeColor = Color.White;
            userManageBtn.Image = Properties.Resources.white_groups;
            userManageBtn.ImageAlign = ContentAlignment.MiddleLeft;
            userManageBtn.Location = new Point(21, 371);
            userManageBtn.Margin = new Padding(3, 2, 3, 2);
            userManageBtn.Name = "userManageBtn";
            userManageBtn.Size = new Size(238, 36);
            userManageBtn.TabIndex = 5;
            userManageBtn.Text = "User Management";
            userManageBtn.UseVisualStyleBackColor = false;
            userManageBtn.Click += userBtn_Click;
            // 
            // enrollBtn
            // 
            enrollBtn.BackColor = Color.Transparent;
            enrollBtn.Cursor = Cursors.Hand;
            enrollBtn.FlatAppearance.BorderSize = 0;
            enrollBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(73, 136, 196);
            enrollBtn.FlatStyle = FlatStyle.Flat;
            enrollBtn.Font = new Font("Century Gothic", 11.25F);
            enrollBtn.ForeColor = Color.White;
            enrollBtn.Image = Properties.Resources.white_list;
            enrollBtn.ImageAlign = ContentAlignment.MiddleLeft;
            enrollBtn.Location = new Point(21, 327);
            enrollBtn.Margin = new Padding(3, 2, 3, 2);
            enrollBtn.Name = "enrollBtn";
            enrollBtn.Size = new Size(238, 39);
            enrollBtn.TabIndex = 4;
            enrollBtn.Text = "Enrollments";
            enrollBtn.UseVisualStyleBackColor = false;
            enrollBtn.Click += enrollmentBtn_Click;
            // 
            // courseBtn
            // 
            courseBtn.BackColor = Color.Transparent;
            courseBtn.Cursor = Cursors.Hand;
            courseBtn.FlatAppearance.BorderSize = 0;
            courseBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(73, 136, 196);
            courseBtn.FlatStyle = FlatStyle.Flat;
            courseBtn.Font = new Font("Century Gothic", 11.25F);
            courseBtn.ForeColor = Color.White;
            courseBtn.Image = Properties.Resources.white_book;
            courseBtn.ImageAlign = ContentAlignment.MiddleLeft;
            courseBtn.Location = new Point(21, 288);
            courseBtn.Margin = new Padding(3, 2, 3, 2);
            courseBtn.Name = "courseBtn";
            courseBtn.Size = new Size(238, 35);
            courseBtn.TabIndex = 3;
            courseBtn.Text = "Courses";
            courseBtn.UseVisualStyleBackColor = false;
            courseBtn.Click += courseBtn_Click;
            // 
            // studentBtn
            // 
            studentBtn.BackColor = Color.Transparent;
            studentBtn.Cursor = Cursors.Hand;
            studentBtn.FlatAppearance.BorderSize = 0;
            studentBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(73, 136, 196);
            studentBtn.FlatStyle = FlatStyle.Flat;
            studentBtn.Font = new Font("Century Gothic", 11.25F);
            studentBtn.ForeColor = Color.White;
            studentBtn.Image = Properties.Resources.white_groups;
            studentBtn.ImageAlign = ContentAlignment.MiddleLeft;
            studentBtn.Location = new Point(21, 248);
            studentBtn.Margin = new Padding(3, 2, 3, 2);
            studentBtn.Name = "studentBtn";
            studentBtn.Size = new Size(238, 35);
            studentBtn.TabIndex = 2;
            studentBtn.Text = "Student";
            studentBtn.UseVisualStyleBackColor = false;
            studentBtn.Click += studentBtn_Click;
            // 
            // viewPanel
            // 
            viewPanel.BackColor = Color.White;
            viewPanel.Controls.Add(pictureBox2);
            viewPanel.Controls.Add(label3);
            viewPanel.Controls.Add(label2);
            viewPanel.Controls.Add(label1);
            viewPanel.Controls.Add(grayline3);
            viewPanel.Controls.Add(Home);
            viewPanel.Controls.Add(pictureBox1);
            viewPanel.Controls.Add(waveDesign);
            viewPanel.Location = new Point(292, 61);
            viewPanel.Margin = new Padding(3, 2, 3, 2);
            viewPanel.Name = "viewPanel";
            viewPanel.Size = new Size(704, 410);
            viewPanel.TabIndex = 3;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.mainform;
            pictureBox2.Location = new Point(443, 70);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(239, 215);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Century Gothic", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(15, 40, 84);
            label3.Location = new Point(34, 161);
            label3.Margin = new Padding(0);
            label3.Name = "label3";
            label3.Size = new Size(163, 41);
            label3.TabIndex = 7;
            label3.Text = "System";
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Century Gothic", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(28, 77, 189);
            label2.Location = new Point(34, 121);
            label2.Margin = new Padding(0);
            label2.Name = "label2";
            label2.Size = new Size(406, 52);
            label2.TabIndex = 6;
            label2.Text = "Student Management";
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Century Gothic", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(15, 40, 84);
            label1.Location = new Point(34, 82);
            label1.Margin = new Padding(0);
            label1.Name = "label1";
            label1.Size = new Size(406, 52);
            label1.TabIndex = 5;
            label1.Text = "Welcome to the";
            // 
            // grayline3
            // 
            grayline3.BackColor = Color.FromArgb(212, 212, 212);
            grayline3.Location = new Point(21, 55);
            grayline3.Margin = new Padding(3, 2, 3, 2);
            grayline3.Name = "grayline3";
            grayline3.Size = new Size(661, 1);
            grayline3.TabIndex = 1;
            // 
            // Home
            // 
            Home.AutoSize = true;
            Home.Font = new Font("Century Gothic", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Home.ForeColor = Color.FromArgb(15, 40, 84);
            Home.Location = new Point(69, 10);
            Home.Name = "Home";
            Home.RightToLeft = RightToLeft.Yes;
            Home.Size = new Size(100, 36);
            Home.TabIndex = 1;
            Home.Text = "Home";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.blue_home;
            pictureBox1.Location = new Point(20, 10);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(43, 37);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // waveDesign
            // 
            waveDesign.BackgroundImage = Properties.Resources.waev1;
            waveDesign.BackgroundImageLayout = ImageLayout.Stretch;
            waveDesign.Location = new Point(-23, 308);
            waveDesign.Name = "waveDesign";
            waveDesign.Size = new Size(744, 122);
            waveDesign.TabIndex = 4;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(28, 77, 189);
            headerPanel.Location = new Point(259, -2);
            headerPanel.Margin = new Padding(3, 2, 3, 2);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(788, 58);
            headerPanel.TabIndex = 3;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(222, 222, 222);
            ClientSize = new Size(1006, 480);
            Controls.Add(viewPanel);
            Controls.Add(leftNavPanel);
            Controls.Add(headerPanel);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            leftNavPanel.ResumeLayout(false);
            leftNavPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)logo).EndInit();
            viewPanel.ResumeLayout(false);
            viewPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel leftNavPanel;
        private Panel grayline0;
        private Panel viewPanel;
        private Button LogoutBtn;
        private Button userManageBtn;
        private Button enrollBtn;
        private Button courseBtn;
        private Button studentBtn;
        private Label Home;
        private PictureBox pictureBox1;
        private Panel grayline1;
        private Panel headerPanel;
        private Button homebtn;
        private Button addBtn;
        private Panel grayline3;
        private TextBox filterText;
        private Panel panel1;
        private Panel waveDesign;
        private Label label1;
        private Label label3;
        private Label label2;
        private PictureBox pictureBox2;
        private PictureBox logo;
    }
}