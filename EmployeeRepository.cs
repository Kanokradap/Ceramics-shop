using MySql.Data.MySqlClient;
using System;

namespace project
{
    public class EmployeeRepository
    {
        private string connectionString = "server=localhost;database=stock;user=root;password=;SslMode=none;";

        public Employee GetByUsername(string username)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT id, username, password_hash FROM employees WHERE username=@username LIMIT 1";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Employee
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Username = reader["username"].ToString(),
                            PasswordHash = reader["password_hash"].ToString()
                        };
                    }
                }
            }

            // ถ้าไม่พบ username ให้ return null
            return null;
        }
    }
}
