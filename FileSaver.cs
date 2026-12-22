using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace NotesApp
{
    class FileSaver
    {
        // путь к файлу данных
        public static string path = "data.txt";

        // дописать строку в файл
        public static void Save(string text)
        {
            string line = System.DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + " | " + text;
            File.AppendAllText(path, line + "\n");
        }
    }
}