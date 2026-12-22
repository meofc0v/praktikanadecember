namespace NotesApp
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lblRemTitle = new System.Windows.Forms.Label();
            this.lblRemDate = new System.Windows.Forms.Label();
            this.lblDiary = new System.Windows.Forms.Label();
            this.txtRemTitle = new System.Windows.Forms.TextBox();
            this.dtpRemDate = new System.Windows.Forms.DateTimePicker();
            this.btnAddRem = new System.Windows.Forms.Button();
            this.dgvReminders = new System.Windows.Forms.DataGridView();
            this.btnDone = new System.Windows.Forms.Button();
            this.btnDeleteRem = new System.Windows.Forms.Button();
            this.txtDiary = new System.Windows.Forms.TextBox();
            this.btnAddDiary = new System.Windows.Forms.Button();
            this.btnDeleteDiary = new System.Windows.Forms.Button();
            this.dgvDiary = new System.Windows.Forms.DataGridView();
            this.btnLogout = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReminders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiary)).BeginInit();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(860, 520);
            this.tabControl1.TabIndex = 0;

            // tabPage1
            this.tabPage1.Controls.Add(this.lblRemTitle);
            this.tabPage1.Controls.Add(this.lblRemDate);
            this.tabPage1.Controls.Add(this.txtRemTitle);
            this.tabPage1.Controls.Add(this.dtpRemDate);
            this.tabPage1.Controls.Add(this.btnAddRem);
            this.tabPage1.Controls.Add(this.dgvReminders);
            this.tabPage1.Controls.Add(this.btnDone);
            this.tabPage1.Controls.Add(this.btnDeleteRem);
            this.tabPage1.Location = new System.Drawing.Point(4, 24);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(852, 492);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Напоминания";
            this.tabPage1.UseVisualStyleBackColor = true;

            // lblRemTitle
            this.lblRemTitle.AutoSize = true;
            this.lblRemTitle.Location = new System.Drawing.Point(20, 23);
            this.lblRemTitle.Name = "lblRemTitle";
            this.lblRemTitle.Size = new System.Drawing.Size(65, 15);
            this.lblRemTitle.TabIndex = 0;
            this.lblRemTitle.Text = "Название:";

            // lblRemDate
            this.lblRemDate.AutoSize = true;
            this.lblRemDate.Location = new System.Drawing.Point(280, 23);
            this.lblRemDate.Name = "lblRemDate";
            this.lblRemDate.Size = new System.Drawing.Size(40, 15);
            this.lblRemDate.TabIndex = 1;
            this.lblRemDate.Text = "Когда:";

            // txtRemTitle
            this.txtRemTitle.Location = new System.Drawing.Point(90, 20);
            this.txtRemTitle.Name = "txtRemTitle";
            this.txtRemTitle.Size = new System.Drawing.Size(180, 23);
            this.txtRemTitle.TabIndex = 2;

            // dtpRemDate
            this.dtpRemDate.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpRemDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRemDate.Location = new System.Drawing.Point(330, 20);
            this.dtpRemDate.Name = "dtpRemDate";
            this.dtpRemDate.Size = new System.Drawing.Size(150, 23);
            this.dtpRemDate.TabIndex = 3;

            // btnAddRem
            this.btnAddRem.Location = new System.Drawing.Point(490, 20);
            this.btnAddRem.Name = "btnAddRem";
            this.btnAddRem.Size = new System.Drawing.Size(80, 25);
            this.btnAddRem.TabIndex = 4;
            this.btnAddRem.Text = "Добавить";
            this.btnAddRem.UseVisualStyleBackColor = true;
            this.btnAddRem.Click += new System.EventHandler(this.btnAddRem_Click);

            // btnDone
            this.btnDone.Location = new System.Drawing.Point(580, 20);
            this.btnDone.Name = "btnDone";
            this.btnDone.Size = new System.Drawing.Size(90, 25);
            this.btnDone.TabIndex = 5;
            this.btnDone.Text = "Выполнено";
            this.btnDone.UseVisualStyleBackColor = true;
            this.btnDone.Click += new System.EventHandler(this.btnDone_Click);

            // btnDeleteRem
            this.btnDeleteRem.Location = new System.Drawing.Point(680, 20);
            this.btnDeleteRem.Name = "btnDeleteRem";
            this.btnDeleteRem.Size = new System.Drawing.Size(80, 25);
            this.btnDeleteRem.TabIndex = 6;
            this.btnDeleteRem.Text = "Удалить";
            this.btnDeleteRem.UseVisualStyleBackColor = true;
            this.btnDeleteRem.Click += new System.EventHandler(this.btnDeleteRem_Click);

            // dgvReminders
            this.dgvReminders.AllowUserToAddRows = false;
            this.dgvReminders.Location = new System.Drawing.Point(20, 60);
            this.dgvReminders.Name = "dgvReminders";
            this.dgvReminders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReminders.Size = new System.Drawing.Size(810, 410);
            this.dgvReminders.TabIndex = 7;

            // tabPage2
            this.tabPage2.Controls.Add(this.lblDiary);
            this.tabPage2.Controls.Add(this.txtDiary);
            this.tabPage2.Controls.Add(this.btnAddDiary);
            this.tabPage2.Controls.Add(this.btnDeleteDiary);
            this.tabPage2.Controls.Add(this.dgvDiary);
            this.tabPage2.Location = new System.Drawing.Point(4, 24);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(852, 492);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Дневник";
            this.tabPage2.UseVisualStyleBackColor = true;

            // lblDiary
            this.lblDiary.AutoSize = true;
            this.lblDiary.Location = new System.Drawing.Point(20, 3);
            this.lblDiary.Name = "lblDiary";
            this.lblDiary.Size = new System.Drawing.Size(47, 15);
            this.lblDiary.TabIndex = 0;
            this.lblDiary.Text = "Текст:";

            // txtDiary
            this.txtDiary.Location = new System.Drawing.Point(20, 22);
            this.txtDiary.Multiline = true;
            this.txtDiary.Name = "txtDiary";
            this.txtDiary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDiary.Size = new System.Drawing.Size(810, 80);
            this.txtDiary.TabIndex = 1;

            // btnAddDiary
            this.btnAddDiary.Location = new System.Drawing.Point(20, 110);
            this.btnAddDiary.Name = "btnAddDiary";
            this.btnAddDiary.Size = new System.Drawing.Size(130, 25);
            this.btnAddDiary.TabIndex = 2;
            this.btnAddDiary.Text = "Добавить запись";
            this.btnAddDiary.UseVisualStyleBackColor = true;
            this.btnAddDiary.Click += new System.EventHandler(this.btnAddDiary_Click);

            // btnDeleteDiary
            this.btnDeleteDiary.Location = new System.Drawing.Point(160, 110);
            this.btnDeleteDiary.Name = "btnDeleteDiary";
            this.btnDeleteDiary.Size = new System.Drawing.Size(120, 25);
            this.btnDeleteDiary.TabIndex = 3;
            this.btnDeleteDiary.Text = "Удалить запись";
            this.btnDeleteDiary.UseVisualStyleBackColor = true;
            this.btnDeleteDiary.Click += new System.EventHandler(this.btnDeleteDiary_Click);

            // dgvDiary
            this.dgvDiary.AllowUserToAddRows = false;
            this.dgvDiary.Location = new System.Drawing.Point(20, 150);
            this.dgvDiary.Name = "dgvDiary";
            this.dgvDiary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDiary.Size = new System.Drawing.Size(810, 320);
            this.dgvDiary.TabIndex = 4;

            // btnLogout
            this.btnLogout.Location = new System.Drawing.Point(760, 540);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(112, 30);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Выйти";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // Form3
            this.ClientSize = new System.Drawing.Size(884, 580);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form3";
            this.Text = "Планировщик и дневник с напоминаниями";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReminders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiary)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label lblRemTitle;
        private System.Windows.Forms.Label lblRemDate;
        private System.Windows.Forms.Label lblDiary;
        private System.Windows.Forms.TextBox txtRemTitle;
        private System.Windows.Forms.DateTimePicker dtpRemDate;
        private System.Windows.Forms.Button btnAddRem;
        private System.Windows.Forms.DataGridView dgvReminders;
        private System.Windows.Forms.Button btnDone;
        private System.Windows.Forms.Button btnDeleteRem;
        private System.Windows.Forms.TextBox txtDiary;
        private System.Windows.Forms.Button btnAddDiary;
        private System.Windows.Forms.Button btnDeleteDiary;
        private System.Windows.Forms.DataGridView dgvDiary;
        private System.Windows.Forms.Button btnLogout;
    }
}