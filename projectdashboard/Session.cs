using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projectdashboard.Utils
{
    public static class Session
    {
        public static string Token { get; set; }
        public static string Nama { get; set; }
        public static string NIM { get; set; }
        public static string Prodi { get; set; }

        public static bool IsLoggedIn()
        {
            return !string_IsNullOrEmpty(Token);
        }

        private static bool string_IsNullOrEmpty(string token)
        {
            throw new NotImplementedException();
        }

        public static void Clear()
        {
            Token = null;
            Nama = null;
            NIM = null;
            Prodi = null;
        }
    }
}
