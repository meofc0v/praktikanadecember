using Npgsql;
using System;
using System.Collections.Generic;

namespace NotesApp
{
    class Diary
    {
        // добавить запись
        public static void Add(int userId, string text)
        {
            NpgsqlConnection conn = new NpgsqlConnection(Database.connStr);
            conn.Open();
            string sql = "INSERT INTO diary (user_id, text_encrypted, created_at) VALUES (@user, @text, @date)";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user", userId);
            cmd.Parameters.AddWithValue("@text", Crypto.Encrypt(text));
            cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
            cmd.ExecuteNonQuery();
            conn.Close();
            Logger.Log("Добавлена запись дневника");
            FileSaver.Save("Дневник: " + text);
        }

        // получить записи
        public static List<string[]> Get(int userId)
        {
            List<string[]> list = new List<string[]>();
            NpgsqlConnection conn = new NpgsqlConnection(Database.connStr);
            conn.Open();
            string sql = "SELECT id, text_encrypted, created_at FROM diary WHERE user_id=@user ORDER BY id DESC";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user", userId);
            NpgsqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new string[] {
                    r.GetInt32(0).ToString(),
                    Crypto.Decrypt(r.GetString(1)),
                    r.GetString(2)
                });
            }
            conn.Close();
            return list;
        }

        // удалить запись
        public static void Delete(int id)
        {
            NpgsqlConnection conn = new NpgsqlConnection(Database.connStr);
            conn.Open();
            NpgsqlCommand cmd = new NpgsqlCommand("DELETE FROM diary WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            conn.Close();
            Logger.Log("Удалена запись дневника id=" + id);
            FileSaver.Save("Удалена запись дневника id=" + id);
        }
    }
}