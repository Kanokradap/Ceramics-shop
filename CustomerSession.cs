using System;

namespace project
{
    public static class CustomerSession
    {
        public static bool IsLoggedIn { get; private set; } = false;
        public static int CustomerId { get; private set; } = 0;
        public static string CustomerEmail { get; private set; } = "";

        public static void Login(int id, string email)
        {
            CustomerId = id;
            CustomerEmail = email;
            IsLoggedIn = true;
        }

        public static void Logout()
        {
            CustomerId = 0;
            CustomerEmail = "";
            IsLoggedIn = false;
        }
    }
}
