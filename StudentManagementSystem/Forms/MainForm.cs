using StudentManagementSystem.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace StudentManagementSystem.Forms
{
    public partial class MainForm : Form
    {

        private Button currentActiveButton;
        private Color activeColor;
      
        public MainForm()
        {
            InitializeComponent();

            activeColor = homebtn.BackColor;
            currentActiveButton = homebtn;
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
           activeColor = homebtn.BackColor;
            currentActiveButton = homebtn;
        }

        private void SetActiveButton(Button button)
        {
            if(button == currentActiveButton)
            {
                return; // Button is already active, no need to change
            }

            if (currentActiveButton != null)
            {
                currentActiveButton.BackColor = Color.Transparent;
            }
            currentActiveButton = button;
            currentActiveButton.BackColor = Color.FromArgb(28, 77, 189);
        }


        private void homeBtn_Click(object sender, EventArgs e)
        {
            SetActiveButton((Button)sender);
        }
        
        private void studentBtn_Click(object sender, EventArgs e)
        {
            SetActiveButton((Button)sender);
        }

        private void courseBtn_Click(object sender, EventArgs e)
        {
            SetActiveButton((Button)sender);
        }

        private void enrollmentBtn_Click(object sender, EventArgs e)
        {
            SetActiveButton((Button)sender);
        }

        private void userBtn_Click(object sender, EventArgs e)
        {
            SetActiveButton((Button)sender);
        }



        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.FormClosed += (s, args) => this.Close();
            loginForm.Show();
            this.Hide();
        }

    }
}
