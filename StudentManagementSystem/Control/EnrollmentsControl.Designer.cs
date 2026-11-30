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
            DataGridViewCellStyle dataGridViewCellStyle19 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle20 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle21 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            panel1 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pnlFooter = new Panel();
            button1 = new Button();
            button2 = new Button();
            pnlFooterBorder = new Panel();
            pnlGridCard = new Panel();
            dataGridView1 = new DataGridView();
            pnlBody = new Panel();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlFooter.SuspendLayout();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            pnlBody.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = SystemColors.Control;
            pnlHeader.Controls.Add(panel1);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(pictureBox1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(760, 88);
            pnlHeader.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(212, 212, 212);
            panel1.Location = new Point(28, 88);
            panel1.Name = "panel1";
            panel1.Size = new Size(704, 1);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Century Gothic", 21.75F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(15, 40, 84);
            label1.Location = new Point(83, 22);
            label1.Name = "label1";
            label1.Size = new Size(222, 44);
            label1.TabIndex = 2;
            label1.Text = "Enrollments";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Location = new Point(28, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(49, 49);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = SystemColors.Control;
            pnlFooter.BackgroundImage = Properties.Resources.wave2;
            pnlFooter.BackgroundImageLayout = ImageLayout.Stretch;
            pnlFooter.Controls.Add(button1);
            pnlFooter.Controls.Add(button2);
            pnlFooter.Controls.Add(pnlFooterBorder);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 493);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(760, 71);
            pnlFooter.TabIndex = 2;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackColor = Color.FromArgb(28, 77, 189);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(42, 79, 122);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(28, 77, 141);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(453, 17);
            button1.Name = "button1";
            button1.Size = new Size(140, 40);
            button1.TabIndex = 1;
            button1.Text = "Enroll Student";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button2.BackColor = Color.FromArgb(255, 128, 128);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderColor = Color.FromArgb(73, 136, 196);
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(189, 232, 245);
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(214, 230, 255);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(620, 17);
            button2.Name = "button2";
            button2.Size = new Size(112, 40);
            button2.TabIndex = 0;
            button2.Text = "Remove";
            button2.UseVisualStyleBackColor = false;
            // 
            // pnlFooterBorder
            // 
            pnlFooterBorder.BackColor = Color.FromArgb(214, 230, 255);
            pnlFooterBorder.Dock = DockStyle.Top;
            pnlFooterBorder.Location = new Point(0, 0);
            pnlFooterBorder.Name = "pnlFooterBorder";
            pnlFooterBorder.Size = new Size(760, 1);
            pnlFooterBorder.TabIndex = 3;
            // 
            // pnlGridCard
            // 
            pnlGridCard.BackColor = Color.FromArgb(214, 230, 255);
            pnlGridCard.Controls.Add(dataGridView1);
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Location = new Point(28, 24);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Padding = new Padding(1);
            pnlGridCard.Size = new Size(704, 357);
            pnlGridCard.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridViewCellStyle19.BackColor = Color.FromArgb(244, 248, 253);
            dataGridViewCellStyle19.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle19.SelectionBackColor = Color.FromArgb(214, 230, 255);
            dataGridViewCellStyle19.SelectionForeColor = Color.FromArgb(15, 40, 84);
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle19;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle20.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle20.BackColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle20.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle20.ForeColor = Color.White;
            dataGridViewCellStyle20.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle20.SelectionBackColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle20.SelectionForeColor = Color.White;
            dataGridViewCellStyle20.WrapMode = DataGridViewTriState.False;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle20;
            dataGridView1.ColumnHeadersHeight = 42;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle21.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle21.BackColor = Color.White;
            dataGridViewCellStyle21.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle21.ForeColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle21.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle21.SelectionBackColor = Color.FromArgb(214, 230, 255);
            dataGridViewCellStyle21.SelectionForeColor = Color.FromArgb(15, 40, 84);
            dataGridViewCellStyle21.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle21;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(214, 230, 255);
            dataGridView1.Location = new Point(1, 1);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 38;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(702, 355);
            dataGridView1.TabIndex = 0;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = SystemColors.Control;
            pnlBody.Controls.Add(pnlGridCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 88);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(28, 24, 28, 24);
            pnlBody.Size = new Size(760, 405);
            pnlBody.TabIndex = 1;
            // 
            // EnrollmentsControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pnlBody);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Name = "EnrollmentsControl";
            Size = new Size(760, 564);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            pnlBody.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        // Header
        private Panel pnlHeader;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;

        // Footer
        private Panel pnlFooter;
        private Panel pnlFooterBorder;
        private Button button1;
        private Button button2;
        private Panel pnlGridCard;
        private DataGridView dataGridView1;
        private Panel pnlBody;
    }
}