using System;
using System.Text;

namespace UrlShortenerLib
{
    public class Base62Encoder
    {
        private const string Chars = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

        public string Encode(long id)
        {
            if (id == 0) return Chars[0].ToString();

            var sb = new StringBuilder();
            while (id > 0)
            {
                sb.Insert(0, Chars[(int)(id % 62)]);
                id /= 62;
            }
            return sb.ToString();
        }

        public long Decode(string code)
        {
            long id = 0;
            for (int i = 0; i < code.Length; i++)
            {
                int charIndex = Chars.IndexOf(code[i]);
                if (charIndex < 0) throw new ArgumentException("Invalid character in code.");
                id = id * 62 + charIndex;
            }
            return id;
        }
    }
}