using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace PRS6Shumeyko
{
    internal class SHA256Builder
    {

        public static string ConvertToHash(string text)
        {
            SHA256 sha256 = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            byte[] result = sha256.ComputeHash(bytes);
            StringBuilder builder = new StringBuilder();
            foreach (byte b in result)
                builder.Append(b.ToString("X2"));
            return builder.ToString();  

        }
    }
}
