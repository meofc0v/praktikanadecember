using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace NotesApp
{
    class Logger
    {
        // путь к файлу логов
        public static string path = "app.log";

        // запись строки в лог
        public static void Log(string text)
        {
            string line = System.DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + " " + text;
            File.AppendAllText(path, line + "\n");
        }
    }
}