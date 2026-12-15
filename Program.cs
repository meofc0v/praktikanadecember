namespace NotesApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
            {
                Database.Init();
                ApplicationConfiguration.Initialize();
                Application.Run(new Form1());
            }
    }
}