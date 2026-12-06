using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestSICOSS.Tools
{
    public class Utils
    {
        public static string EncriptarClave(string clave)
        {
            StringBuilder claveEncriptada = new StringBuilder();
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(clave));
                foreach (byte b in bytes)
                {
                    claveEncriptada.Append(b.ToString("x2"));
                }
            }
            return claveEncriptada.ToString();
        }

        public static int SuperDigitoOptimo(long n)
        {
            if (n == 0) return 0;
            return (int)(1 + (n - 1) % 9);
        }
    }
}