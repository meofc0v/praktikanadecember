namespace NotesApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // кнопка войти
        private void btnLogin_Click(object sender, EventArgs e)
        {
            int id = Auth.Login(txtLogin.Text, txtPassword.Text);
            if (id != -1)
            {
                ApiServer.currentUserId = id;
                Form3 f3 = new Form3();
                f3.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }

        // кнопка регистрация
        private void btnRegister_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
        }
    }
}