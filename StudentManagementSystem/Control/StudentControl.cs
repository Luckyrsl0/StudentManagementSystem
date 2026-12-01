using System;
using System.Windows.Forms;

namespace StudentManagementSystem.Control
{
    public partial class StudentControl : UserControl
    {
        public StudentControl()
        {
            InitializeComponent();
            Load += StudentControl_Load;
        }

        private void StudentControl_Load(object? sender, EventArgs e)
        {
            if (!DesignMode)
            {
                LoadStudents();
            }
        }

        public void LoadStudents()
        {
            try
            {
                var repo = new StudentRepository();
                dataGridView1.DataSource = repo.GetAllStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to load student records: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}