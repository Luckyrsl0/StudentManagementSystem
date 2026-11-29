using MySqlConnector;
using StudentManagementSystem.Model;
using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace StudentManagementSystem.Control
{
    public partial class AdministratorControl : UserControl
    {
        private readonly Administrator? currentAdmin;
        private bool isPasswordVisible = false;
        public AdministratorControl()
        {
            InitializeComponent();
        }

        // Constructor nga tawagon gikan sa MainForm
        public AdministratorControl(Administrator admin) : this()
        {
            this.currentAdmin = admin;
        }

        private void eyeIcon_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;

            if (isPasswordVisible)
            {
                txtPassword.UseSystemPasswordChar = false;
                eyeIcon.Image = Properties.Resources.showEyeIcon;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
                eyeIcon.Image = Properties.Resources.hiddenEyeIcon;
            }
        }

        private void clearBtn_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtRole.Clear();
        }
    }
}