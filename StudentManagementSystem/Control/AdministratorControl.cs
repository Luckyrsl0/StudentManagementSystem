using MySqlConnector;
using StudentManagementSystem.Model;
using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace StudentManagementSystem.Control
{
    public partial class AdministratorControl : UserControl, ISearchableControl
    {
        private readonly Administrator? currentAdmin;
        private bool isPasswordVisible = false;
        private readonly UserRepository userRepository = new UserRepository();
        // Ang gi-search nga text gikan sa sidebar (null kung wala pa)
        private string? activeSearchText;
        public AdministratorControl()
        {
            InitializeComponent();
            this.Load += AdministratorControl_Load;
        }

        // Constructor nga tawagon gikan sa MainForm
        public AdministratorControl(Administrator admin) : this()
        {
            this.currentAdmin = admin;
        }

        private void eyeIcon_Click(object? sender, EventArgs e)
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

        private void createBtn_Click(object? sender, EventArgs e)
        {
            Administrator? admin = currentAdmin ?? User.CurrentLoggedInUser as Administrator;
            if (admin == null)
            {
                MessageBox.Show("Only an authenticated administrator can create accounts.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = txtUsername.Text.Trim();
            string plainPassword = txtPassword.Text;
            string roleInput = txtRole.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(plainPassword) ||
                string.IsNullOrWhiteSpace(roleInput))
            {
                MessageBox.Show("Please enter username, password, and role.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(plainPassword);
            User newUser;

            if (roleInput.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                // Leaving adminCode empty lets UserRepository auto-generate ADM-00X
                newUser = new Administrator(0, username, hashedPassword, string.Empty);
            }
            else if (roleInput.Equals("Registrar", StringComparison.OrdinalIgnoreCase))
            {
                // Leaving employeeNo empty lets UserRepository auto-generate REG-00X
                newUser = new RegistrarStaff(0, username, hashedPassword, string.Empty, "Registrar Office");
            }
            else
            {
                newUser = new SystemUser(0, username, hashedPassword, roleInput);
            }

            if (admin.CreateAccount(newUser, out string errorMessage))
            {
                MessageBox.Show($"User '{username}' created successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadUsersGrid(); // Refresh the DataGridView
            }
            else
            {
                MessageBox.Show($"Failed to create user: {errorMessage}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteBtn_Click(object? sender, EventArgs e)
        {
            Administrator? admin = currentAdmin ?? User.CurrentLoggedInUser as Administrator;
            if (admin == null)
            {
                MessageBox.Show("Only an authenticated administrator can delete accounts.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (userData.SelectedRows.Count == 0 && userData.CurrentRow == null)
            {
                MessageBox.Show("Please select a user from the table to delete.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = userData.SelectedRows.Count > 0
                ? userData.SelectedRows[0]
                : userData.CurrentRow!;

            if (!int.TryParse(selectedRow.Cells["User ID"].Value?.ToString(), out int targetUserId))
            {
                MessageBox.Show("Unable to read the selected user's ID.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string targetUsername = selectedRow.Cells["Username"].Value?.ToString() ?? "this user";

            if (targetUserId == admin.UserId)
            {
                MessageBox.Show("You cannot delete your own logged-in account.",
                    "Action Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete user '{targetUsername}' (ID: {targetUserId})?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            if (admin.DeleteAccount(targetUserId, out string errorMessage))
            {
                MessageBox.Show($"User '{targetUsername}' deleted successfully.",
                    "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadUsersGrid();
            }
            else
            {
                MessageBox.Show($"Failed to delete user: {errorMessage}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AdministratorControl_Load(object? sender, EventArgs e)
        {
            if (!DesignMode)
            {
                LoadUsersGrid();
            }
        }

        private void LoadUsersGrid()
        {
            try
            {
                userData.DataSource = userRepository.GetAllUsers();
                userData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                userData.ReadOnly = true;
                userData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                userData.AllowUserToAddRows = false;

                // Kung naay active nga search gikan sa sidebar, i-apply dayon
                if (!string.IsNullOrWhiteSpace(activeSearchText))
                {
                    SearchFilterHelper.ApplyRowFilter(
                        userData.DataSource as DataTable, activeSearchText);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load users: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /// <summary>
        /// Tawagon sa MainForm kung mag-type ang user sa sidebar search box.
        /// Naka-live filter ni sa DataTable so dili na kinahanglan mag-query sa DB.
        /// </summary>
        public void ApplySearch(string searchText)
        {
            activeSearchText = searchText;

            if (userData.DataSource is not DataTable table)
                return;

            SearchFilterHelper.ApplyRowFilter(table, searchText);
        }

        /// <summary>
        /// Tawagon sa MainForm kung manglimpyo na ang sidebar search box.
        /// </summary>
        public void ClearSearch()
        {
            activeSearchText = null;

            if (userData.DataSource is not DataTable table)
                return;

            SearchFilterHelper.ApplyRowFilter(table, null);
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