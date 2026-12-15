using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace NotesApp
{
    class Database
    {
        public static string path = "notes.db";

        public static void Init()
        {
            SqliteConnection conn = new SqliteConnection("Data Source=" + path);
            conn.Open();

            string sql = "CREATE TABLE IF NOT EXISTS users (" +
                         "id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                         "login TEXT UNIQUE, " +
                         "password_hash TEXT)";

            SqliteCommand cmd = new SqliteCommand(sql, conn);
            cmd.ExecuteNonQuery();

            sql = "CREATE TABLE IF NOT EXISTS notes (" +
                  "id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                  "user_id INTEGER, " +
                  "title TEXT, " +
                  "text_encrypted TEXT, " +
                  "created_at TEXT)";

            cmd = new SqliteCommand(sql, conn);
            cmd.ExecuteNonQuery();

            conn.Close();
        }
    }
}
