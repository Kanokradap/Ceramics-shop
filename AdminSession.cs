using MySql.Data.MySqlClient;
using System;

namespace project
{
    public static class AdminSession
    {
        private static string connectionString = "server=localhost;database=stock;user=root;password=;SslMode=none;";

        public static bool IsLoggedIn { get; private set; } = false;
        public static string Username { get; private set; }
        public static int UserId { get; private set; }

        // Login รับ username และ password
        public static bool Login(string username, string password)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT id, username FROM employees WHERE username=@username AND password=@password LIMIT 1";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    UserId = Convert.ToInt32(reader["id"]);
                    Username = reader["username"].ToString();
                    IsLoggedIn = true;
                    return true;
                }
                else
                {
                    IsLoggedIn = false;
                    return false;
                }
            }
        }

        public static void Logout()
        {
            IsLoggedIn = false;
            Username = null;
            UserId = 0;
        }
    }
}
