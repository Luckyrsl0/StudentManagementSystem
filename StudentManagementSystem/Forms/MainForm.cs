using StudentManagementSystem.Control;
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
        private readonly User? currentUser;
        private UserControl? activeControl = null;

        // Default constructor (kinahanglan sa Visual Studio Designer)
        public MainForm()
        {
            InitializeComponent();

            activeColor = homebtn.BackColor;
            currentActiveButton = homebtn;
        }

        // Constructor nga gamiton gikan sa LoginForm
        public MainForm(User loggedInUser) : this()
        {
            this.currentUser = loggedInUser;
            ApplyRolePermissions();
        }

        private void ApplyRolePermissions()
        {
            // Admin lang ang makakita ug makagamit sa User Management button
            bool isAdmin = currentUser is Administrator || currentUser?.Role == "Admin";
            userManageBtn.Enabled = isAdmin;
            userManageBtn.ForeColor = isAdmin ? Color.White : Color.Gray;
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            activeColor = homebtn.BackColor;
            currentActiveButton = homebtn;
        }

        private void SetActiveButton(Button button)
        {
            if (button == currentActiveButton)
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

        // Ilisan ang sulod sa viewPanel og UserControl
        private void LoadViewControl(UserControl control)
        {
            if (activeControl != null)
            {
                viewPanel.Controls.Remove(activeControl);
                activeControl.Dispose();
                activeControl = null;
            }

            // Itago una ang default Home elements sulod sa viewPanel
            foreach (System.Windows.Forms.Control c in viewPanel.Controls)
            {
                c.Visible = false;
            }

            activeControl = control;
            control.Dock = DockStyle.Fill;
            viewPanel.Controls.Add(control);
            control.BringToFront();
        }

        // Ibalik ang default Home screen sa viewPanel
        private void ShowHomeView()
        {
            if (activeControl != null)
            {
                viewPanel.Controls.Remove(activeControl);
                activeControl.Dispose();
                activeControl = null;
            }

            foreach (System.Windows.Forms.Control c in viewPanel.Controls)
            {
                c.Visible = true;
            }
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            if (activeControl is NewStudentControl) return; // Avoids reloading if already open

            SetActiveButton((Button)sender);
            LoadViewControl(new NewStudentControl());
        }

        private void homeBtn_Click(object sender, EventArgs e)
        {
            SetActiveButton((Button)sender);
            ShowHomeView();
        }

        private void studentBtn_Click(object sender, EventArgs e)
        {
            if (activeControl is StudentControl) return; // Avoids reloading if already open

            SetActiveButton((Button)sender);
            LoadViewControl(new StudentControl());
        }

        private void courseBtn_Click(object sender, EventArgs e)
        {
            if (activeControl is Course_Control) return; // Avoids reloading if already open

            SetActiveButton((Button)sender);
            LoadViewControl(new Course_Control());
        }

        private void enrollmentBtn_Click(object sender, EventArgs e)
        {
            if (activeControl is EnrollmentsControl) return; // Avoids reloading if already open)'


            SetActiveButton((Button)sender);
            LoadViewControl(new EnrollmentsControl());
        }

        private void userBtn_Click(object sender, EventArgs e)
        {
            if (currentUser is not Administrator admin)
            {
                MessageBox.Show("Access Denied: Administrators only.", "Unauthorized", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetActiveButton((Button)sender);
            LoadViewControl(new AdministratorControl(admin));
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