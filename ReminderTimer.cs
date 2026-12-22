using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NotesApp
{
    class ReminderTimer
    {
        // запуск таймера проверки напоминаний
        public static void Start()
        {
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 30000;
            timer.Tick += OnTick;
            timer.Start();
        }

        // проверка каждые 30 секунд
        private static void OnTick(object sender, EventArgs e)
        {
            if (ApiServer.currentUserId == -1) return;

            var list = Reminders.Get(ApiServer.currentUserId);
            string now = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

            foreach (var r in list)
            {
                if (r[3] == "0" && r[2] == now)
                {
                    MessageBox.Show("Напоминание: " + r[1], "Планировщик");
                    Reminders.MarkDone(int.Parse(r[0]));
                }
            }
        }
    }
}