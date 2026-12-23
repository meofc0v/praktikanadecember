namespace NotesApp
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            LoadReminders();
            LoadDiary();

            // подпись с временем внизу
            Label lblTime = new Label();
            lblTime.Location = new System.Drawing.Point(20, 545);
            lblTime.Size = new System.Drawing.Size(300, 20);
            lblTime.Name = "lblTime";
            lblTime.Text = "Время: " + WinApi.GetTimeString();
            this.Controls.Add(lblTime);

            // таймер обновления каждую секунду
            System.Windows.Forms.Timer clockTimer = new System.Windows.Forms.Timer();
            clockTimer.Interval = 1000;
            clockTimer.Tick += OnClockTick;
            clockTimer.Start();
        }

        // обновление часов
        private void OnClockTick(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c.Name == "lblTime")
                {
                    c.Text = "Время: " + WinApi.GetTimeString();
                }
            }
        }

        // загрузка таблицы напоминаний
        private void LoadReminders()
        {
            dgvReminders.Rows.Clear();
            dgvReminders.Columns.Clear();
            dgvReminders.Columns.Add("id", "ID");
            dgvReminders.Columns.Add("title", "Название");
            dgvReminders.Columns.Add("remind_at", "Когда");
            dgvReminders.Columns.Add("is_done", "Выполнено");

            var list = Reminders.Get(ApiServer.currentUserId);
            foreach (var r in list)
            {
                dgvReminders.Rows.Add(r[0], r[1], r[2], r[3] == "0" ? "нет" : "да");
            }
        }

        // загрузка таблицы дневника
        private void LoadDiary()
        {
            dgvDiary.Rows.Clear();
            dgvDiary.Columns.Clear();
            dgvDiary.Columns.Add("id", "ID");
            dgvDiary.Columns.Add("text", "Текст");
            dgvDiary.Columns.Add("date", "Дата");

            var list = Diary.Get(ApiServer.currentUserId);
            foreach (var d in list)
            {
                dgvDiary.Rows.Add(d[0], d[1], d[2]);
            }
        }

        // добавление напоминания
        private void btnAddRem_Click(object sender, EventArgs e)
        {
            string date = dtpRemDate.Value.ToString("dd.MM.yyyy HH:mm");
            Reminders.Add(ApiServer.currentUserId, txtRemTitle.Text, date);
            txtRemTitle.Text = "";
            LoadReminders();
        }

        // отметить выполненным
        private void btnDone_Click(object sender, EventArgs e)
        {
            if (dgvReminders.SelectedRows.Count > 0)
            {
                int id = int.Parse(dgvReminders.SelectedRows[0].Cells[0].Value!.ToString());
                Reminders.MarkDone(id);
                LoadReminders();
            }
        }

        // удалить напоминание
        private void btnDeleteRem_Click(object sender, EventArgs e)
        {
            if (dgvReminders.SelectedRows.Count > 0)
            {
                int id = int.Parse(dgvReminders.SelectedRows[0].Cells[0].Value!.ToString());
                Reminders.Delete(id);
                LoadReminders();
            }
        }

        // добавить запись дневника
        private void btnAddDiary_Click(object sender, EventArgs e)
        {
            Diary.Add(ApiServer.currentUserId, txtDiary.Text);
            txtDiary.Text = "";
            LoadDiary();
        }

        // удалить запись дневника
        private void btnDeleteDiary_Click(object sender, EventArgs e)
        {
            if (dgvDiary.SelectedRows.Count > 0)
            {
                int id = int.Parse(dgvDiary.SelectedRows[0].Cells[0].Value!.ToString());
                Diary.Delete(id);
                LoadDiary();
            }
        }

        // выйти
        private void btnLogout_Click(object sender, EventArgs e)
        {
            ApiServer.currentUserId = -1;
            Form1 f1 = new Form1();
            f1.Show();
            this.Close();
        }
    }
}