using System;
using System.Windows.Forms;
using MySqlConnector;
using StudentManagementSystem.Model;
using System.ComponentModel;

namespace StudentManagementSystem.Control
{
    public partial class NewStudentControl : UserControl
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public User? CurrentUser { get; set; }

        // Optional event so your MainForm can refresh StudentControl after a save
        public event EventHandler? StudentSaved;

        public NewStudentControl()
        {
            InitializeComponent();
            btnSave.Click += BtnSave_Click;
            btnClear.Click += BtnClear_Click;

            // Sensible default for college students so birthDate isn't set to today
            dtpBirthDate.MaxDate = DateTime.Today.AddDays(-1);
            dtpBirthDate.Value = DateTime.Today.AddYears(-18);
        }

        public NewStudentControl(User? currentUser) : this()
        {
            CurrentUser = currentUser;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (!mtxtStudentId.MaskCompleted)
            {
                MessageBox.Show("Please enter a complete Student ID (e.g., 2026-00001).",
                    "Invalid Student ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mtxtStudentId.Focus();
                return;
            }

            if (cboYearLevel.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a Year Level.",
                    "Missing Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboYearLevel.Focus();
                return;
            }

            string studentId = mtxtStudentId.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            DateTime birthDate = dtpBirthDate.Value.Date;
            string program = txtProgram.Text.Trim();
            int yearLevel = cboYearLevel.SelectedIndex + 1;
            string email = txtEmail.Text.Trim();

            Student student = new Student(studentId, firstName, lastName, birthDate, program, yearLevel, email);

            if (!student.Validate())
            {
                MessageBox.Show(
                    "Please complete all fields with a valid email address and a birth date in the past.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var repo = new StudentRepository();
                if (repo.Exists(student.StudentId))
                {
                    MessageBox.Show($"Student ID '{student.StudentId}' is already registered.",
                        "Duplicate Student ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    mtxtStudentId.Focus();
                    return;
                }

                bool saved;
                if (CurrentUser is RegistrarStaff registrar)
                {
                    saved = registrar.RegisterStudent(student);
                }
                else
                {
                    student.RegisteredBy = CurrentUser?.UserId;
                    saved = student.Save();
                }

                if (saved)
                {
                    MessageBox.Show($"Student '{student.GetFullName()}' has been registered.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    StudentSaved?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show("Failed to save the student record.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("A student with this Student ID or Email already exists.",
                    "Duplicate Record", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        public void ClearFields()
        {
            mtxtStudentId.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtProgram.Clear();
            txtEmail.Clear();
            cboYearLevel.SelectedIndex = -1;
            dtpBirthDate.Value = DateTime.Today.AddYears(-18);
            mtxtStudentId.Focus();
        }
    }
}