namespace NotesApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // стандартная инициализация winforms
            ApplicationConfiguration.Initialize();
            // создание таблиц в базе
            Database.Init();
            // запуск локального api
            ApiServer.Start();
            // запуск таймера напоминаний
            ReminderTimer.Start();
            // запуск главного окна
            Application.Run(new Form1());
        }
    }
}