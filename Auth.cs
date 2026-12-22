using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace NotesApp
{
    class Auth
    {
        // регистрация нового пользователя
        public static bool Register(string login, string password)
        {
            try
            {
                NpgsqlConnection conn = new NpgsqlConnection(Database.connStr);
                conn.Open();
                string sql = "INSERT INTO users (login, password_hash) VALUES (@login, @pass)";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@pass", Crypto.Hash(password));
                cmd.ExecuteNonQuery();
                conn.Close();
                Logger.Log("Регистрация: " + login);
                FileSaver.Save("Регистрация: " + login);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // вход, возвращает id или -1
        public static int Login(string login, string password)
        {
            NpgsqlConnection conn = new NpgsqlConnection(Database.connStr);
            conn.Open();
            string sql = "SELECT id FROM users WHERE login=@login AND password_hash=@pass";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@pass", Crypto.Hash(password));
            object result = cmd.ExecuteScalar();
            conn.Close();

            if (result != null)
            {
                Logger.Log("Вход: " + login);
                FileSaver.Save("Вход: " + login);
                return Convert.ToInt32(result);
            }
            Logger.Log("Неудачный вход: " + login);
            return -1;
        }
    }
}