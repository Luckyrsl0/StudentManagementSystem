namespace StudentManagementSystem
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            logoImage = new PictureBox();
            personIcon = new PictureBox();
            panel1 = new Panel();
            panel2 = new Panel();
            eyeIcon = new PictureBox();
            loginBtn = new Button();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            forgotPasswordLink = new Label();
            wavesPanel = new Panel();
            ExitLabel = new Label();
            loginLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)logoImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)personIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)eyeIcon).BeginInit();
            wavesPanel.SuspendLayout();
            SuspendLayout();
            // 
            // logoImage
            // 
            logoImage.BackColor = Color.Transparent;
            logoImage.BackgroundImageLayout = ImageLayout.Zoom;
            logoImage.Image = Properties.Resources.logo;
            logoImage.Location = new Point(83, 59);
            logoImage.Name = "logoImage";
            logoImage.Size = new Size(307, 179);
            logoImage.SizeMode = PictureBoxSizeMode.Zoom;
            logoImage.TabIndex = 0;
            logoImage.TabStop = false;
            // 
            // personIcon
            // 
            personIcon.Image = Properties.Resources.person;
            personIcon.Location = new Point(573, 76);
            personIcon.Name = "personIcon";
            personIcon.Size = new Size(50, 41);
            personIcon.SizeMode = PictureBoxSizeMode.Zoom;
            personIcon.TabIndex = 1;
            personIcon.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(15, 40, 84);
            panel1.Location = new Point(573, 123);
            panel1.Name = "panel1";
            panel1.Size = new Size(342, 3);
            panel1.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(15, 40, 84);
            panel2.Location = new Point(573, 221);
            panel2.Name = "panel2";
            panel2.Size = new Size(342, 3);
            panel2.TabIndex = 4;
            // 
            // eyeIcon
            // 
            eyeIcon.Cursor = Cursors.Hand;
            eyeIcon.Image = Properties.Resources.hiddenEyeIcon;
            eyeIcon.Location = new Point(573, 173);
            eyeIcon.Name = "eyeIcon";
            eyeIcon.Size = new Size(50, 41);
            eyeIcon.SizeMode = PictureBoxSizeMode.Zoom;
            eyeIcon.TabIndex = 3;
            eyeIcon.TabStop = false;
            eyeIcon.Click += eyeIcon_Click;
            // 
            // loginBtn
            // 
            loginBtn.BackColor = Color.FromArgb(15, 40, 84);
            loginBtn.Cursor = Cursors.Hand;
            loginBtn.FlatAppearance.BorderColor = Color.FromArgb(15, 40, 84);
            loginBtn.FlatAppearance.BorderSize = 0;
            loginBtn.FlatStyle = FlatStyle.Flat;
            loginBtn.Font = new Font("Century Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginBtn.ForeColor = SystemColors.Control;
            loginBtn.Location = new Point(651, 277);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(201, 65);
            loginBtn.TabIndex = 5;
            loginBtn.TabStop = false;
            loginBtn.Text = "Log in";
            loginBtn.UseVisualStyleBackColor = false;
            loginBtn.Click += loginBtn_Click;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(248, 250, 252);
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.ForeColor = Color.FromArgb(28, 77, 141);
            txtUsername.Location = new Point(634, 84);
            txtUsername.Margin = new Padding(3, 4, 3, 4);
            txtUsername.Multiline = true;
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(285, 29);
            txtUsername.TabIndex = 7;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(248, 250, 252);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.FromArgb(28, 77, 141);
            txtPassword.Location = new Point(630, 181);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(285, 25);
            txtPassword.TabIndex = 8;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // forgotPasswordLink
            // 
            forgotPasswordLink.AutoSize = true;
            forgotPasswordLink.Cursor = Cursors.Hand;
            forgotPasswordLink.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            forgotPasswordLink.ForeColor = Color.FromArgb(28, 77, 141);
            forgotPasswordLink.Location = new Point(789, 227);
            forgotPasswordLink.Name = "forgotPasswordLink";
            forgotPasswordLink.Size = new Size(130, 20);
            forgotPasswordLink.TabIndex = 11;
            forgotPasswordLink.Text = "Forgot Password";
            forgotPasswordLink.Click += forgotPasswordLink_Click;
            // 
            // wavesPanel
            // 
            wavesPanel.BackgroundImage = Properties.Resources.wave;
            wavesPanel.BackgroundImageLayout = ImageLayout.Stretch;
            wavesPanel.Controls.Add(ExitLabel);
            wavesPanel.Controls.Add(loginLabel);
            wavesPanel.Location = new Point(-5, 59);
            wavesPanel.Margin = new Padding(3, 4, 3, 4);
            wavesPanel.Name = "wavesPanel";
            wavesPanel.Size = new Size(1022, 404);
            wavesPanel.TabIndex = 12;
            // 
            // ExitLabel
            // 
            ExitLabel.AutoSize = true;
            ExitLabel.BackColor = Color.Transparent;
            ExitLabel.Cursor = Cursors.Hand;
            ExitLabel.FlatStyle = FlatStyle.Flat;
            ExitLabel.Font = new Font("Century Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ExitLabel.ForeColor = Color.White;
            ExitLabel.Location = new Point(731, 287);
            ExitLabel.Name = "ExitLabel";
            ExitLabel.Size = new Size(52, 30);
            ExitLabel.TabIndex = 10;
            ExitLabel.Text = "Exit";
            ExitLabel.Click += ExitLabel_Click;
            // 
            // loginLabel
            // 
            loginLabel.AutoSize = true;
            loginLabel.BackColor = Color.Transparent;
            loginLabel.Font = new Font("Segoe UI Black", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginLabel.ForeColor = Color.FromArgb(15, 40, 84);
            loginLabel.Location = new Point(151, 182);
            loginLabel.Name = "loginLabel";
            loginLabel.Size = new Size(178, 60);
            loginLabel.TabIndex = 7;
            loginLabel.Text = "LOG IN";
            loginLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1011, 436);
            Controls.Add(forgotPasswordLink);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(loginBtn);
            Controls.Add(panel2);
            Controls.Add(eyeIcon);
            Controls.Add(panel1);
            Controls.Add(personIcon);
            Controls.Add(logoImage);
            Controls.Add(wavesPanel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)logoImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)personIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)eyeIcon).EndInit();
            wavesPanel.ResumeLayout(false);
            wavesPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox logoImage;
        private PictureBox personIcon;
        private Panel panel1;
        private Panel panel2;
        private PictureBox eyeIcon;
        private Button loginBtn;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label forgotPasswordLink;
        private Panel wavesPanel;
        private Label ExitLabel;
        private Label loginLabel;
    }
}