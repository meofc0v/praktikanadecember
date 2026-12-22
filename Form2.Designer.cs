namespace NotesApp
{
    partial class Form2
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
            this.lblRegLogin = new System.Windows.Forms.Label();
            this.lblRegPassword = new System.Windows.Forms.Label();
            this.lblRegPassword2 = new System.Windows.Forms.Label();
            this.txtRegLogin = new System.Windows.Forms.TextBox();
            this.txtRegPassword = new System.Windows.Forms.TextBox();
            this.txtRegPassword2 = new System.Windows.Forms.TextBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblRegLogin
            this.lblRegLogin.AutoSize = true;
            this.lblRegLogin.Location = new System.Drawing.Point(20, 43);
            this.lblRegLogin.Name = "lblRegLogin";
            this.lblRegLogin.Size = new System.Drawing.Size(52, 15);
            this.lblRegLogin.TabIndex = 0;
            this.lblRegLogin.Text = "Логин:";

            // lblRegPassword
            this.lblRegPassword.AutoSize = true;
            this.lblRegPassword.Location = new System.Drawing.Point(20, 83);
            this.lblRegPassword.Name = "lblRegPassword";
            this.lblRegPassword.Size = new System.Drawing.Size(52, 15);
            this.lblRegPassword.TabIndex = 1;
            this.lblRegPassword.Text = "Пароль:";

            // lblRegPassword2
            this.lblRegPassword2.AutoSize = true;
            this.lblRegPassword2.Location = new System.Drawing.Point(20, 123);
            this.lblRegPassword2.Name = "lblRegPassword2";
            this.lblRegPassword2.Size = new System.Drawing.Size(52, 15);
            this.lblRegPassword2.TabIndex = 2;
            this.lblRegPassword2.Text = "Повтор:";

            // txtRegLogin
            this.txtRegLogin.Location = new System.Drawing.Point(100, 40);
            this.txtRegLogin.Name = "txtRegLogin";
            this.txtRegLogin.Size = new System.Drawing.Size(200, 23);
            this.txtRegLogin.TabIndex = 3;

            // txtRegPassword
            this.txtRegPassword.Location = new System.Drawing.Point(100, 80);
            this.txtRegPassword.Name = "txtRegPassword";
            this.txtRegPassword.Size = new System.Drawing.Size(200, 23);
            this.txtRegPassword.TabIndex = 4;
            this.txtRegPassword.UseSystemPasswordChar = true;

            // txtRegPassword2
            this.txtRegPassword2.Location = new System.Drawing.Point(100, 120);
            this.txtRegPassword2.Name = "txtRegPassword2";
            this.txtRegPassword2.Size = new System.Drawing.Size(200, 23);
            this.txtRegPassword2.TabIndex = 5;
            this.txtRegPassword2.UseSystemPasswordChar = true;

            // btnCreate
            this.btnCreate.Location = new System.Drawing.Point(100, 170);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(200, 30);
            this.btnCreate.TabIndex = 6;
            this.btnCreate.Text = "Создать";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);

            // Form2
            this.ClientSize = new System.Drawing.Size(400, 250);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.txtRegPassword2);
            this.Controls.Add(this.txtRegPassword);
            this.Controls.Add(this.txtRegLogin);
            this.Controls.Add(this.lblRegPassword2);
            this.Controls.Add(this.lblRegPassword);
            this.Controls.Add(this.lblRegLogin);
            this.Name = "Form2";
            this.Text = "Регистрация";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblRegLogin;
        private System.Windows.Forms.Label lblRegPassword;
        private System.Windows.Forms.Label lblRegPassword2;
        private System.Windows.Forms.TextBox txtRegLogin;
        private System.Windows.Forms.TextBox txtRegPassword;
        private System.Windows.Forms.TextBox txtRegPassword2;
        private System.Windows.Forms.Button btnCreate;
    }
}