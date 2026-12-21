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

            // Kung naay search text sa sidebar, i-forward sa bag-ong control
            // para magpadayon ang search bisan nag-switch ug module.
            // Sa mga module controls, i-save ra niya ang text una (way DataSource
            // pa man) ug i-apply dayon sa ilang Load event human ma-load ang data.
            if (!string.IsNullOrWhiteSpace(filterText.Text) &&
                control is ISearchableControl searchable)
            {
                searchable.ApplySearch(filterText.Text);
            }
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            if (activeControl is NewStudentControl) return; // Avoids reloading if already
            LoadViewControl(new NewStudentControl());
        }

        private void homeBtn_Click(object sender, EventArgs e)
        {
            SetActiveButton((Button)sender);
            ShowHomeView();

            // Kung naay search text, limpyohi aron mobalik ang normal
            // nga view (ang TextChanged na ang mo-handle sa reset).
            if (!string.IsNullOrWhiteSpace(filterText.Text))
            {
                filterText.Clear();
            }
        }

        // ===== Sidebar Search =====

        /// <summary>
        /// Mo-handle sa text change sa sidebar search box. Kung naay text:
        /// 1. Kung ang aktibo nga control kay searchable (ISearchableControl),
        ///    i-live filter dayon ang iyang data.
        /// 2. Kung naa sa Home screen (walay aktibo nga control), ablihan ang
        ///    global SearchResultsControl nga nagpakita sa Students, Courses,
        ///    ug Enrollments results nga tanan.
        /// Kung way text na: ibalik ang normal view.
        /// </summary>
        private void filterText_TextChanged(object? sender, EventArgs e)
        {
            string searchText = filterText.Text;

            if (string.IsNullOrWhiteSpace(searchText))
            {
                // Way search text - ibalik ang normal view
                if (activeControl is SearchResultsControl)
                {
                    ShowHomeView();
                }
                else if (activeControl is ISearchableControl searchable)
                {
                    searchable.ClearSearch();
                }

                return;
            }

            // Naay search text
            if (activeControl is SearchResultsControl resultsControl)
            {
                // Nasa SearchResults na gihapon - i-update lang
                resultsControl.ApplySearch(searchText);
            }
            else if (activeControl is ISearchableControl searchableControl)
            {
                // Nasa usa sa mga module - i-filter live
                searchableControl.ApplySearch(searchText);
            }
            else
            {
                // Nasa Home screen - ablihan ang global search results view.
                // Ang search forwarding sulod sa LoadViewControl na ang
                // mo-aply sa search text, usa ra ka query.
                LoadViewControl(new SearchResultsControl());
            }
        }

        /// <summary>
        /// ESC key sa search box = limpyohi ang search ug ibalik ang normal view.
        /// </summary>
        private void filterText_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                filterText.Clear();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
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