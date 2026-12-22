namespace NotesApp
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        // кнопка создать
        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtRegPassword.Text != txtRegPassword2.Text)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }
            if (Auth.Register(txtRegLogin.Text, txtRegPassword.Text))
            {
                MessageBox.Show("Готово");
                this.Close();
            }
            else
            {
                MessageBox.Show("Логин занят");
            }
        }
    }
}