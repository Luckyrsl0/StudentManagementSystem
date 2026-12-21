namespace StudentManagementSystem.Control
{
    partial class EnrollmentsControl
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            pnlHeaderDivider = new Panel();
            lblEnrollmentsTitle = new Label();
            picEnrollmentsIcon = new PictureBox();
            pnlGridCard = new Panel();
            dgvEnrollments = new DataGridView();
            pnlBody = new Panel();
            btnRemoveEnrollment = new Button();
            btnEnrollStudent = new Button();
            pnlFooterBorder = new Panel();
            pnlFooter = new Panel();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picEnrollmentsIcon).BeginInit();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEnrollments).BeginInit();
            pnlBody.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = SystemColors.Control;
            pnlHeader.Controls.Add(pnlHeaderDivider);
            pnlHeader.Controls.Add(lblEnrollmentsTitle);
            pnlHeader.Controls.Add(picEnrollmentsIcon);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 2, 3, 2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(704, 59);
            pnlHeader.TabIndex = 0;
            // 
            // pnlHeaderDivider
            // 
            pnlHeaderDivider.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeaderDivider.BackColor = Color.FromArgb(212, 212, 212);
            pnlHeaderDivider.Location = new Point(21, 55);
            pnlHeaderDivider.Margin = new Padding(3, 2, 3, 2);
            pnlHeaderDivider.Name = "pnlHeaderDivider";
            pnlHeaderDivider.Size = new Size(655, 1);
            pnlHeaderDivider.TabIndex = 0;
            // 
            // lblEnrollmentsTitle
            // 
            lblEnrollmentsTitle.AutoSize = true;
            lblEnrollmentsTitle.BackColor = Color.Transparent;
            lblEnrollmentsTitle.Font = new Font("Century Gothic", 21.75F, FontStyle.Bold);
            lblEnrollmentsTitle.ForeColor = Color.FromArgb(15, 40, 84);
            lblEnrollmentsTitle.Location = new Point(71, 9);
            lblEnrollmentsTitle.Name = "lblEnrollmentsTitle";
            lblEnrollmentsTitle.Size = new Size(174, 36);
            lblEnrollmentsTitle.TabIndex = 2;
            lblEnrollmentsTitle.Text = "Enrollments";
            // 
            // picEnrollmentsIcon
            // 
            picEnrollmentsIcon.BackColor = Color.Transparent;
            picEnrollmentsIcon.Image = Properties.Resources.list;
            picEnrollmentsIcon.Location = new Point(22, 9);
            picEnrollmentsIcon.Margin = new Padding(3, 2, 3, 2);
            picEnrollmentsIcon.Name = "picEnrollmentsIcon";
            picEnrollmentsIcon.Size = new Size(43, 37);
            picEnrollmentsIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picEnrollmentsIcon.TabIndex = 3;
            picEnrollmentsIcon.TabStop = false;
            // 
            // pnlGridCard
            // 
            pnlGridCard.BackColor = Color.FromArgb(214, 230, 255);
            pnlGridCard.Controls.Add(dgvEnrollments);
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Location = new Point(24, 18);
            pnlGridCard.Margin = new Padding(3, 2, 3, 2);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Padding = new Padding(1);
            pnlGridCard.Size = new Size(656, 298);
            pnlGridCard.TabIndex = 0;
            // 
            // dgvEnrollments
            // 
            dgvEnrollments.AllowUserToAddRows = false;
            dgvEnrollments.AllowUserToDeleteRows = false;
            dgvEnrollments.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(244, 248, 253);
            dataGridViewCellStyle1.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(214, 230, 255);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(15, 40, 84);
            dgvEnrollments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvEnrollments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEnrollments.BackgroundColor = SystemColors.Control;
            dgvEnrollments.BorderStyle = BorderStyle.None;
            dgvEnrollments.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvEnrollments.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvEnrollments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvEnrollments.ColumnHeadersHeight = 42;
            dgvEnrollments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle3.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(214, 230, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvEnrollments.DefaultCellStyle = dataGridViewCellStyle3;
            dgvEnrollments.Dock = DockStyle.Fill;
            dgvEnrollments.EnableHeadersVisualStyles = false;
            dgvEnrollments.GridColor = Color.FromArgb(214, 230, 255);
            dgvEnrollments.Location = new Point(1, 1);
            dgvEnrollments.Margin = new Padding(3, 2, 3, 2);
            dgvEnrollments.MultiSelect = false;
            dgvEnrollments.Name = "dgvEnrollments";
            dgvEnrollments.ReadOnly = true;
            dgvEnrollments.RowHeadersVisible = false;
            dgvEnrollments.RowHeadersWidth = 51;
            dgvEnrollments.RowTemplate.Height = 38;
            dgvEnrollments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEnrollments.Size = new Size(654, 296);
            dgvEnrollments.TabIndex = 0;
            dgvEnrollments.CellDoubleClick += dgvEnrollments_CellDoubleClick;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = SystemColors.Control;
            pnlBody.Controls.Add(pnlGridCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 59);
            pnlBody.Margin = new Padding(3, 2, 3, 2);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(24, 18, 24, 18);
            pnlBody.Size = new Size(704, 334);
            pnlBody.TabIndex = 1;
            // 
            // btnRemoveEnrollment
            // 
            btnRemoveEnrollment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRemoveEnrollment.BackColor = Color.FromArgb(255, 128, 128);
            btnRemoveEnrollment.Cursor = Cursors.Hand;
            btnRemoveEnrollment.FlatAppearance.BorderColor = Color.FromArgb(73, 136, 196);
            btnRemoveEnrollment.FlatAppearance.MouseDownBackColor = Color.FromArgb(189, 232, 245);
            btnRemoveEnrollment.FlatAppearance.MouseOverBackColor = Color.FromArgb(214, 230, 255);
            btnRemoveEnrollment.FlatStyle = FlatStyle.Flat;
            btnRemoveEnrollment.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            btnRemoveEnrollment.ForeColor = Color.White;
            btnRemoveEnrollment.Location = new Point(558, 13);
            btnRemoveEnrollment.Margin = new Padding(3, 2, 3, 2);
            btnRemoveEnrollment.Name = "btnRemoveEnrollment";
            btnRemoveEnrollment.Size = new Size(122, 39);
            btnRemoveEnrollment.TabIndex = 0;
            btnRemoveEnrollment.Text = "Remove";
            btnRemoveEnrollment.UseVisualStyleBackColor = false;
            btnRemoveEnrollment.Click += btnRemoveEnrollment_Click;
            // 
            // btnEnrollStudent
            // 
            btnEnrollStudent.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEnrollStudent.BackColor = Color.FromArgb(28, 77, 189);
            btnEnrollStudent.Cursor = Cursors.Hand;
            btnEnrollStudent.FlatAppearance.BorderSize = 0;
            btnEnrollStudent.FlatAppearance.MouseDownBackColor = Color.FromArgb(42, 79, 122);
            btnEnrollStudent.FlatAppearance.MouseOverBackColor = Color.FromArgb(28, 77, 141);
            btnEnrollStudent.FlatStyle = FlatStyle.Flat;
            btnEnrollStudent.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            btnEnrollStudent.ForeColor = Color.White;
            btnEnrollStudent.Location = new Point(420, 13);
            btnEnrollStudent.Margin = new Padding(3, 2, 3, 2);
            btnEnrollStudent.Name = "btnEnrollStudent";
            btnEnrollStudent.Size = new Size(122, 39);
            btnEnrollStudent.TabIndex = 1;
            btnEnrollStudent.Text = "Enroll Student";
            btnEnrollStudent.UseVisualStyleBackColor = false;
            btnEnrollStudent.Click += btnEnrollStudent_Click;
            // 
            // pnlFooterBorder
            // 
            pnlFooterBorder.BackColor = Color.FromArgb(214, 230, 255);
            pnlFooterBorder.Dock = DockStyle.Top;
            pnlFooterBorder.Location = new Point(0, 0);
            pnlFooterBorder.Margin = new Padding(3, 2, 3, 2);
            pnlFooterBorder.Name = "pnlFooterBorder";
            pnlFooterBorder.Size = new Size(704, 1);
            pnlFooterBorder.TabIndex = 3;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = SystemColors.Control;
            pnlFooter.BackgroundImage = Properties.Resources.wave2;
            pnlFooter.BackgroundImageLayout = ImageLayout.Stretch;
            pnlFooter.Controls.Add(btnEnrollStudent);
            pnlFooter.Controls.Add(btnRemoveEnrollment);
            pnlFooter.Controls.Add(pnlFooterBorder);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 393);
            pnlFooter.Margin = new Padding(3, 2, 3, 2);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(704, 67);
            pnlFooter.TabIndex = 2;
            // 
            // EnrollmentsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pnlBody);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 2, 3, 2);
            Name = "EnrollmentsControl";
            Size = new Size(704, 460);
            Load += EnrollmentsControl_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picEnrollmentsIcon).EndInit();
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEnrollments).EndInit();
            pnlBody.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlHeaderDivider;
        private PictureBox picEnrollmentsIcon;
        private Label lblEnrollmentsTitle;

        private Panel pnlGridCard;
        private DataGridView dgvEnrollments;
        private Panel pnlBody;

        private Button btnRemoveEnrollment;
        private Button btnEnrollStudent;
        private Panel pnlFooterBorder;
        private Panel pnlFooter;
    }
}