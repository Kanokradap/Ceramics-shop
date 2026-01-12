using System;
using System.Security.Cryptography;
using System.Text;

namespace project
{
    public class AuthService
    {
        private EmployeeRepository repo = new EmployeeRepository();

        public Employee Login(string username, string password)
        {
            var emp = repo.GetByUsername(username);
            if (emp != null && VerifyPassword(password, emp.PasswordHash))
                return emp;
            return null;
        }

        private bool VerifyPassword(string password, string hash)
        {
            if (string.IsNullOrEmpty(hash)) return false;

            // แปลงรหัสผ่าน input เป็น SHA256
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                string hashedInput = BitConverter.ToString(bytes).Replace("-", "").ToLower();

                // เปรียบเทียบ hash ที่เก็บกับ hash ที่ input
                return hashedInput == hash.ToLower();
            }
        }
    }
}
