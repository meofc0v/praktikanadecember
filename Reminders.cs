using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace NotesApp
{
    class Reminders
    {
        // добавить напоминание
        public static void Add(int userId, string title, string remindAt)
        {
            NpgsqlConnection conn = new NpgsqlConnection(Database.connStr);
            conn.Open();
            string sql = "INSERT INTO reminders (user_id, title, remind_at, is_done) VALUES (@user, @title, @remind, 0)";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user", userId);
            cmd.Parameters.AddWithValue("@title", title);
            cmd.Parameters.AddWithValue("@remind", remindAt);
            cmd.ExecuteNonQuery();
            conn.Close();
            Logger.Log("Добавлено напоминание: " + title);
            FileSaver.Save("Напоминание: " + title + " | " + remindAt);
        }

        // получить все напоминания пользователя
        public static List<string[]> Get(int userId)
        {
            List<string[]> list = new List<string[]>();
            NpgsqlConnection conn = new NpgsqlConnection(Database.connStr);
            conn.Open();
            string sql = "SELECT id, title, remind_at, is_done FROM reminders WHERE user_id=@user ORDER BY remind_at";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user", userId);
            NpgsqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new string[] {
                    r.GetInt32(0).ToString(),
                    r.GetString(1),
                    r.GetString(2),
                    r.GetInt32(3).ToString()
                });
            }
            conn.Close();
            return list;
        }

        // отметить выполненным
        public static void MarkDone(int id)
        {
            NpgsqlConnection conn = new NpgsqlConnection(Database.connStr);
            conn.Open();
            NpgsqlCommand cmd = new NpgsqlCommand("UPDATE reminders SET is_done=1 WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            conn.Close();
            Logger.Log("Напоминание выполнено id=" + id);
            FileSaver.Save("Выполнено напоминание id=" + id);
        }

        // удалить напоминание
        public static void Delete(int id)
        {
            NpgsqlConnection conn = new NpgsqlConnection(Database.connStr);
            conn.Open();
            NpgsqlCommand cmd = new NpgsqlCommand("DELETE FROM reminders WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            conn.Close();
            Logger.Log("Удалено напоминание id=" + id);
            FileSaver.Save("Удалено напоминание id=" + id);
        }
    }
}