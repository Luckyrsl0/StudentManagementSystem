using StudentManagementSystem.Model;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentManagementSystem.Control
{
    public partial class EditStudentControl : UserControl
    {
        private string studentId = string.Empty;

        public Student? UpdatedStudent { get; private set; }

        public event EventHandler? SaveSucceeded;
        public event EventHandler? Cancelled;

        internal Button SaveButton => btnSave;
        internal Button CancelButton => btnCancel;

        // Kinahanglan ni para ma-open sa Visual Studio WinForms Designer
        public EditStudentControl()
        {
            InitializeComponent();
        }

        public EditStudentControl(Student student) : this()
        {
            LoadStudentData(student);
        }

        public void LoadStudentData(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            studentId = student.StudentId;

            DateTime maxBirthDate = DateTime.Today.AddDays(-1);
            DateTime initialBirthDate = student.BirthDate.Date > maxBirthDate
                ? maxBirthDate
                : (student.BirthDate.Date < DateTimePicker.MinimumDateTime
                    ? DateTimePicker.MinimumDateTime
                    : student.BirthDate.Date);

            txtStudentId.Text = student.StudentId;
            txtFirstName.Text = student.FirstName;
            txtLastName.Text = student.LastName;

            dtpBirthDate.MinDate = DateTimePicker.MinimumDateTime;
            dtpBirthDate.MaxDate = DateTimePicker.MaximumDateTime;
            dtpBirthDate.Value = initialBirthDate;
            dtpBirthDate.MaxDate = maxBirthDate;

            txtProgram.Text = student.Program;
            numYearLevel.Value = Math.Max(1, Math.Min(6, student.YearLevel));
            txtEmail.Text = student.Email;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            var candidate = new Student(
                studentId,
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim(),
                dtpBirthDate.Value.Date,
                txtProgram.Text.Trim(),
                (int)numYearLevel.Value,
                txtEmail.Text.Trim());

            if (!candidate.Validate())
            {
                MessageBox.Show(
                    "Please fill in all fields with a valid email, a birth date in the past, and a year level between 1 and 6.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            UpdatedStudent = candidate;
            SaveSucceeded?.Invoke(this, EventArgs.Empty);
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            Cancelled?.Invoke(this, EventArgs.Empty);
        }

        public static bool ShowEditDialog(Student student, IWin32Window? owner = null)
        {
            if (student == null)
                return false;

            using var dialog = new Form
            {
                Text = "Edit Student",
                ClientSize = new Size(390, 320),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = owner != null ? FormStartPosition.CenterParent : FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var editControl = new EditStudentControl(student)
            {
                Dock = DockStyle.Fill
            };

            editControl.SaveSucceeded += (_, _) =>
            {
                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            };

            editControl.Cancelled += (_, _) =>
            {
                dialog.DialogResult = DialogResult.Cancel;
                dialog.Close();
            };

            dialog.Controls.Add(editControl);
            dialog.AcceptButton = editControl.SaveButton;
            dialog.CancelButton = editControl.CancelButton;

            DialogResult result = owner != null ? dialog.ShowDialog(owner) : dialog.ShowDialog();
            if (result != DialogResult.OK || editControl.UpdatedStudent == null)
                return false;

            Student updated = editControl.UpdatedStudent;
            student.FirstName = updated.FirstName;
            student.LastName = updated.LastName;
            student.BirthDate = updated.BirthDate;
            student.Program = updated.Program;
            student.YearLevel = updated.YearLevel;
            student.Email = updated.Email;

            return true;
        }
    }
}