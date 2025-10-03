using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace MOVIE
{
    public static class Calculator
    {
        public static readonly string[] SecurityQuestion = new string[5]{
            "What was your first pet's name?",
            "What is the name of your best friend from childhood?",
            "What is the name of your favorite restaurant?",
            "What is the name of your favorite movie or book?",
            "What city were you born in?"
        };

        public static string SHA256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = sha256.ComputeHash(inputBytes);
                // Convert the byte array to a hexadecimal string
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

        public static string SHA256HashReverse(string hex)
        {
            int length = hex.Length / 2;
            byte[] bytes = new byte[length];
            for (int i = 0; i < length; i++)
            {
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return bytes.ToString();
        }

        private static readonly Dictionary<char, char> VietnameseDiacriticsRemovalMap = new Dictionary<char, char>
    {
        // Nguyên âm 'a' và các biến thể
        { 'á', 'a' }, { 'à', 'a' }, { 'ả', 'a' }, { 'ã', 'a' }, { 'ạ', 'a' },
        { 'ă', 'a' }, { 'ắ', 'a' }, { 'ặ', 'a' }, { 'ằ', 'a' }, { 'ẳ', 'a' }, { 'ẵ', 'a' },
        { 'â', 'a' }, { 'ấ', 'a' }, { 'ầ', 'a' }, { 'ẩ', 'a' }, { 'ẫ', 'a' }, { 'ậ', 'a' },

        // Nguyên âm 'e' và các biến thể
        { 'é', 'e' }, { 'è', 'e' }, { 'ẻ', 'e' }, { 'ẽ', 'e' }, { 'ẹ', 'e' },
        { 'ê', 'e' }, { 'ế', 'e' }, { 'ề', 'e' }, { 'ể', 'e' }, { 'ễ', 'e' }, { 'ệ', 'e' },

        // Nguyên âm 'i' và các biến thể
        { 'í', 'i' }, { 'ì', 'i' }, { 'ỉ', 'i' }, { 'ĩ', 'i' }, { 'ị', 'i' },

        // Nguyên âm 'o' và các biến thể
        { 'ó', 'o' }, { 'ò', 'o' }, { 'ỏ', 'o' }, { 'õ', 'o' }, { 'ọ', 'o' },
        { 'ô', 'o' }, { 'ố', 'o' }, { 'ồ', 'o' }, { 'ổ', 'o' }, { 'ỗ', 'o' }, { 'ộ', 'o' },
        { 'ơ', 'o' }, { 'ớ', 'o' }, { 'ờ', 'o' }, { 'ở', 'o' }, { 'ỡ', 'o' }, { 'ợ', 'o' },

        // Nguyên âm 'u' và các biến thể
        { 'ú', 'u' }, { 'ù', 'u' }, { 'ủ', 'u' }, { 'ũ', 'u' }, { 'ụ', 'u' },
        { 'ư', 'u' }, { 'ứ', 'u' }, { 'ừ', 'u' }, { 'ử', 'u' }, { 'ữ', 'u' }, { 'ự', 'u' },

        // Nguyên âm 'y' và các biến thể
        { 'ý', 'y' }, { 'ỳ', 'y' }, { 'ỷ', 'y' }, { 'ỹ', 'y' }, { 'ỵ', 'y' },

        // Phụ âm
        { 'đ', 'd' },
    };

        public static string RemoveDiacritics(this string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            text = text.ToLowerInvariant();
            var stringBuilder = new StringBuilder();

            foreach (char c in text)
            {
                if (VietnameseDiacriticsRemovalMap.ContainsKey(c))
                {
                    stringBuilder.Append(VietnameseDiacriticsRemovalMap[c]);
                }
                else if (!String.IsNullOrWhiteSpace(c.ToString()) && !String.IsNullOrEmpty(c.ToString()))
                {
                    stringBuilder.Append(c);
                }
            }
            return stringBuilder.ToString();
        }

        public static string ConvertNameSong(this string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            return text.Replace(' ', '-').RemoveDiacritics();
        }
    }
}
