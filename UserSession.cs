using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project
{
    public static class UserSession
    {
        public static bool IsLoggedIn { get; private set; } = false;
        public static string Email { get; private set; }

        public static void Login(string email)
        {
            Email = email;
            IsLoggedIn = true;
        }

        public static void Logout()
        {
            Email = null;
            IsLoggedIn = false;
        }
    }
}

