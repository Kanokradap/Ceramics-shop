using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace project
{
    public partial class Form2 : Form
    {
        string connectionString = "server=localhost;database=stock;user=root;password=;SslMode=none;";

        public Form2()
        {
            InitializeComponent();
            this.AcceptButton = button1;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }
        private void RegisterUser(string name, string Email, string TelephoneNumber, string Password, string confirmpassword)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "INSERT INTO users (name, Email, TelephoneNumber, Password, confirmpassword) " +
                           "VALUES (@name, @Email, @TelephoneNumber, @Password, @confirmpassword)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        // 🔹 นำค่าจากฟอร์มใส่เข้า SQL
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@TelephoneNumber", TelephoneNumber);
                        cmd.Parameters.AddWithValue("@Password", Password);
                        cmd.Parameters.AddWithValue("@confirmpassword", confirmpassword);

                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("บันทึกข้อมูลสำเร็จ!");

                    //Form1 nextForm = new Form1();
                    //nextForm.Show();
                    this.Close(); // ปิด Form 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message);
                }
            }
        }


        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            string Name = textBox.Text.Trim();
            string Email = textBox1.Text.Trim();
            string TelephoneNumber = textBox2.Text.Trim();
            string Password = textBox3.Text.Trim();
            string Confirmpassword = textBox4.Text.Trim();

            // ตรวจสอบว่ากรอกครบทุกช่องไหม
            if (!string.IsNullOrEmpty(Name) &&
                !string.IsNullOrEmpty(Email) &&
                !string.IsNullOrEmpty(TelephoneNumber) &&
                !string.IsNullOrEmpty(Password) &&
                !string.IsNullOrEmpty(Confirmpassword))
            {
                // ตรวจสอบความยาวรหัสผ่าน >= 6 ตัวอักษร
                if (Password.Length < 6)
                {
                    MessageBox.Show("Password must be at least 6 characters long.",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                    return; // หยุดการทำงาน
                }

                // ตรวจสอบว่ารหัสผ่านตรงกันไหม
                if (Password != Confirmpassword)
                {
                    MessageBox.Show("Password and Confirm Password do not match.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return; // หยุดการทำงาน
                }

                // ถ้าข้อมูลครบและรหัสผ่านตรงกัน → บันทึกลงฐานข้อมูล
                RegisterUser(Name, Email, TelephoneNumber, Password, Confirmpassword);
            }
            else
            {
                // ถ้าไม่ครบ → แจ้งเตือน
                MessageBox.Show("Please fill in all fields.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }





        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
