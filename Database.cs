using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Npgsql;

namespace NotesApp
{
    class Database
    {
        // строка подключения к postgresql
        public static string connStr = "Host=localhost;Port=5432;Username=postgres;Password=19467382;Database=notes_app";

        // создание таблиц при старте
        public static void Init()
        {
            NpgsqlConnection conn = new NpgsqlConnection(connStr);
            conn.Open();

            // таблица пользователей
            string sql = "CREATE TABLE IF NOT EXISTS users (" +
                         "id SERIAL PRIMARY KEY, " +
                         "login TEXT UNIQUE, " +
                         "password_hash TEXT)";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
            cmd.ExecuteNonQuery();

            // таблица напоминаний
            sql = "CREATE TABLE IF NOT EXISTS reminders (" +
                  "id SERIAL PRIMARY KEY, " +
                  "user_id INTEGER, " +
                  "title TEXT, " +
                  "remind_at TEXT, " +
                  "is_done INTEGER DEFAULT 0)";
            cmd = new NpgsqlCommand(sql, conn);
            cmd.ExecuteNonQuery();

            // таблица дневника
            sql = "CREATE TABLE IF NOT EXISTS diary (" +
                  "id SERIAL PRIMARY KEY, " +
                  "user_id INTEGER, " +
                  "text_encrypted TEXT, " +
                  "created_at TEXT)";
            cmd = new NpgsqlCommand(sql, conn);
            cmd.ExecuteNonQuery();

            conn.Close();
        }
    }
}
