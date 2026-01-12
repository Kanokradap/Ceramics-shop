using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project
{
    public static class CurrentUserSession
    {
        public static Employee CurrentUser { get; private set; }
        public static bool IsLoggedIn => CurrentUser != null;

        public static void Login(Employee emp) => CurrentUser = emp;
        public static void Logout() => CurrentUser = null;
    }

}
