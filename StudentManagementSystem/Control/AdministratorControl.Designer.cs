namespace StudentManagementSystem.Control
{
    partial class AdministratorControl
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
            loginPanel = new Panel();
            logoPicture = new PictureBox();
            eyeIcon = new PictureBox();
            panel6 = new Panel();
            clearBtn = new Button();
            createBtn = new Button();
            panel5 = new Panel();
            panel4 = new Panel();
            panel3 = new Panel();
            txtRole = new TextBox();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            tablePanel = new Panel();
            panel1 = new Panel();
            systemAccLabel = new Label();
            deleteBtn = new Button();
            userData = new DataGridView();
            panel7 = new Panel();
            userManageLabel = new Label();
            peronPicture = new PictureBox();
            loginPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logoPicture).BeginInit();
            ((System.ComponentModel.ISupportInitialize)eyeIcon).BeginInit();
            tablePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)userData).BeginInit();
            ((System.ComponentModel.ISupportInitialize)peronPicture).BeginInit();
            SuspendLayout();
            // 
            // loginPanel
            // 
            loginPanel.BackColor = Color.FromArgb(15, 40, 84);
            loginPanel.Controls.Add(logoPicture);
            loginPanel.Controls.Add(eyeIcon);
            loginPanel.Controls.Add(panel6);
            loginPanel.Controls.Add(clearBtn);
            loginPanel.Controls.Add(createBtn);
            loginPanel.Controls.Add(panel5);
            loginPanel.Controls.Add(panel4);
            loginPanel.Controls.Add(panel3);
            loginPanel.Controls.Add(txtRole);
            loginPanel.Controls.Add(txtPassword);
            loginPanel.Controls.Add(txtUsername);
            loginPanel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loginPanel.Location = new Point(20, 59);
            loginPanel.Margin = new Padding(4);
            loginPanel.Name = "loginPanel";
            loginPanel.Size = new Size(307, 397);
            loginPanel.TabIndex = 0;
            // 
            // logoPicture
            // 
            logoPicture.Image = Properties.Resources.logo;
            logoPicture.Location = new Point(13, 10);
            logoPicture.Name = "logoPicture";
            logoPicture.Size = new Size(279, 83);
            logoPicture.SizeMode = PictureBoxSizeMode.Zoom;
            logoPicture.TabIndex = 9;
            logoPicture.TabStop = false;
            // 
            // eyeIcon
            // 
            eyeIcon.Cursor = Cursors.Hand;
            eyeIcon.Image = Properties.Resources.hiddenEyeIcon;
            eyeIcon.Location = new Point(244, 140);
            eyeIcon.Name = "eyeIcon";
            eyeIcon.Size = new Size(48, 41);
            eyeIcon.SizeMode = PictureBoxSizeMode.Zoom;
            eyeIcon.TabIndex = 8;
            eyeIcon.TabStop = false;
            eyeIcon.Click += eyeIcon_Click;
            // 
            // panel6
            // 
            panel6.BackColor = Color.Transparent;
            panel6.BackgroundImage = Properties.Resources.waev1;
            panel6.BackgroundImageLayout = ImageLayout.Stretch;
            panel6.Location = new Point(-5, 318);
            panel6.Name = "panel6";
            panel6.Size = new Size(321, 83);
            panel6.TabIndex = 7;
            // 
            // clearBtn
            // 
            clearBtn.BackColor = Color.FromArgb(244, 177, 131);
            clearBtn.Cursor = Cursors.Hand;
            clearBtn.FlatAppearance.BorderColor = Color.FromArgb(244, 177, 131);
            clearBtn.FlatAppearance.BorderSize = 0;
            clearBtn.FlatStyle = FlatStyle.Flat;
            clearBtn.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold);
            clearBtn.ForeColor = Color.White;
            clearBtn.Location = new Point(163, 266);
            clearBtn.Margin = new Padding(4);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(129, 41);
            clearBtn.TabIndex = 6;
            clearBtn.Text = "Clear";
            clearBtn.UseVisualStyleBackColor = false;
            clearBtn.Click += clearBtn_Click;
            // 
            // createBtn
            // 
            createBtn.BackColor = Color.FromArgb(28, 77, 189);
            createBtn.Cursor = Cursors.Hand;
            createBtn.FlatAppearance.BorderColor = Color.FromArgb(28, 77, 189);
            createBtn.FlatAppearance.BorderSize = 0;
            createBtn.FlatStyle = FlatStyle.Flat;
            createBtn.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold);
            createBtn.ForeColor = Color.White;
            createBtn.Location = new Point(13, 266);
            createBtn.Margin = new Padding(4);
            createBtn.Name = "createBtn";
            createBtn.Size = new Size(142, 41);
            createBtn.TabIndex = 5;
            createBtn.Text = "Create";
            createBtn.UseVisualStyleBackColor = false;
            createBtn.Click += createBtn_Click;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(28, 77, 189);
            panel5.Location = new Point(13, 237);
            panel5.Margin = new Padding(4);
            panel5.Name = "panel5";
            panel5.Size = new Size(280, 3);
            panel5.TabIndex = 4;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(28, 77, 189);
            panel4.Location = new Point(13, 133);
            panel4.Margin = new Padding(4);
            panel4.Name = "panel4";
            panel4.Size = new Size(280, 3);
            panel4.TabIndex = 4;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(28, 77, 189);
            panel3.Location = new Point(13, 185);
            panel3.Margin = new Padding(4);
            panel3.Name = "panel3";
            panel3.Size = new Size(280, 3);
            panel3.TabIndex = 3;
            // 
            // txtRole
            // 
            txtRole.BackColor = Color.FromArgb(15, 40, 84);
            txtRole.BorderStyle = BorderStyle.None;
            txtRole.Font = new Font("Century Gothic", 11.25F);
            txtRole.ForeColor = Color.White;
            txtRole.Location = new Point(13, 205);
            txtRole.Margin = new Padding(4);
            txtRole.Name = "txtRole";
            txtRole.PlaceholderText = "Role";
            txtRole.Size = new Size(279, 19);
            txtRole.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(15, 40, 84);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Century Gothic", 11.25F);
            txtPassword.ForeColor = Color.White;
            txtPassword.Location = new Point(13, 152);
            txtPassword.Margin = new Padding(4);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(279, 19);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(15, 40, 84);
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Cursor = Cursors.IBeam;
            txtUsername.Font = new Font("Century Gothic", 11.25F);
            txtUsername.ForeColor = Color.White;
            txtUsername.Location = new Point(13, 100);
            txtUsername.Margin = new Padding(4);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(279, 19);
            txtUsername.TabIndex = 0;
            // 
            // tablePanel
            // 
            tablePanel.BackColor = Color.FromArgb(15, 40, 84);
            tablePanel.Controls.Add(panel1);
            tablePanel.Controls.Add(systemAccLabel);
            tablePanel.Controls.Add(deleteBtn);
            tablePanel.Controls.Add(userData);
            tablePanel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tablePanel.Location = new Point(335, 59);
            tablePanel.Margin = new Padding(4);
            tablePanel.Name = "tablePanel";
            tablePanel.Size = new Size(362, 397);
            tablePanel.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(212, 212, 212);
            panel1.Location = new Point(17, 45);
            panel1.Name = "panel1";
            panel1.Size = new Size(332, 1);
            panel1.TabIndex = 3;
            // 
            // systemAccLabel
            // 
            systemAccLabel.AutoSize = true;
            systemAccLabel.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            systemAccLabel.ForeColor = Color.White;
            systemAccLabel.Location = new Point(17, 10);
            systemAccLabel.Name = "systemAccLabel";
            systemAccLabel.Size = new Size(185, 25);
            systemAccLabel.TabIndex = 8;
            systemAccLabel.Text = "System Accounts";
            // 
            // deleteBtn
            // 
            deleteBtn.BackColor = Color.IndianRed;
            deleteBtn.Cursor = Cursors.Hand;
            deleteBtn.FlatAppearance.BorderColor = Color.IndianRed;
            deleteBtn.FlatAppearance.BorderSize = 0;
            deleteBtn.FlatStyle = FlatStyle.Flat;
            deleteBtn.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold);
            deleteBtn.ForeColor = Color.White;
            deleteBtn.Location = new Point(194, 351);
            deleteBtn.Margin = new Padding(4);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(155, 41);
            deleteBtn.TabIndex = 7;
            deleteBtn.Text = "Delete";
            deleteBtn.UseVisualStyleBackColor = false;
            deleteBtn.Click += deleteBtn_Click;
            // 
            // userData
            // 
            userData.AllowUserToAddRows = false;
            userData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            userData.BackgroundColor = Color.FromArgb(42, 79, 122);
            userData.BorderStyle = BorderStyle.None;
            userData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            userData.Location = new Point(17, 52);
            userData.MultiSelect = false;
            userData.Name = "userData";
            userData.ReadOnly = true;
            userData.RowHeadersWidth = 51;
            userData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            userData.Size = new Size(331, 293);
            userData.TabIndex = 0;
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(212, 212, 212);
            panel7.Location = new Point(21, 55);
            panel7.Name = "panel7";
            panel7.Size = new Size(676, 1);
            panel7.TabIndex = 2;
            // 
            // userManageLabel
            // 
            userManageLabel.AutoSize = true;
            userManageLabel.FlatStyle = FlatStyle.Flat;
            userManageLabel.Font = new Font("Century Gothic", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            userManageLabel.ForeColor = Color.FromArgb(15, 40, 84);
            userManageLabel.Location = new Point(70, 12);
            userManageLabel.Name = "userManageLabel";
            userManageLabel.Size = new Size(274, 36);
            userManageLabel.TabIndex = 3;
            userManageLabel.Text = "User Management";
            // 
            // peronPicture
            // 
            peronPicture.Image = Properties.Resources.person;
            peronPicture.Location = new Point(21, 12);
            peronPicture.Name = "peronPicture";
            peronPicture.Size = new Size(43, 37);
            peronPicture.SizeMode = PictureBoxSizeMode.Zoom;
            peronPicture.TabIndex = 4;
            peronPicture.TabStop = false;
            // 
            // AdministratorControl
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(peronPicture);
            Controls.Add(userManageLabel);
            Controls.Add(panel7);
            Controls.Add(tablePanel);
            Controls.Add(loginPanel);
            Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "AdministratorControl";
            Size = new Size(704, 460);
            loginPanel.ResumeLayout(false);
            loginPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)logoPicture).EndInit();
            ((System.ComponentModel.ISupportInitialize)eyeIcon).EndInit();
            tablePanel.ResumeLayout(false);
            tablePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)userData).EndInit();
            ((System.ComponentModel.ISupportInitialize)peronPicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel loginPanel;
        private TextBox txtRole;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private Panel tablePanel;
        private Button clearBtn;
        private Button createBtn;
        private Panel panel5;
        private Panel panel4;
        private Panel panel3;
        private Panel panel6;
        private Panel panel7;
        private DataGridView userData;
        private Button deleteBtn;
        private Label systemAccLabel;
        private Label userManageLabel;
        private PictureBox peronPicture;
        private PictureBox eyeIcon;
        private Panel panel1;
        private PictureBox logoPicture;
    }
}
