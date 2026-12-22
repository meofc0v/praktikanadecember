using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace NotesApp
{
    class Crypto
    {
        // хеш пароля sha256
        public static string Hash(string password)
        {
            SHA256 sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return System.Convert.ToBase64String(bytes);
        }

        // шифрование текста aes
        public static string Encrypt(string text)
        {
            byte[] key = Encoding.UTF8.GetBytes("1234567890123456");
            byte[] iv = Encoding.UTF8.GetBytes("1234567890123456");
            Aes aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            byte[] input = Encoding.UTF8.GetBytes(text);
            byte[] output = aes.CreateEncryptor().TransformFinalBlock(input, 0, input.Length);
            return System.Convert.ToBase64String(output);
        }

        // расшифровка текста
        public static string Decrypt(string text)
        {
            byte[] key = Encoding.UTF8.GetBytes("1234567890123456");
            byte[] iv = Encoding.UTF8.GetBytes("1234567890123456");
            Aes aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            byte[] input = System.Convert.FromBase64String(text);
            byte[] output = aes.CreateDecryptor().TransformFinalBlock(input, 0, input.Length);
            return Encoding.UTF8.GetString(output);
        }
    }
}
