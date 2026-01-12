using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Net.Mail;


namespace project
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // ซ่อนรหัสผ่านตลอดเวลา
            textBox2.UseSystemPasswordChar = true;

            // ตั้งค่า Enter key ให้กด Enter เพื่อ Login
            this.AcceptButton = button1;

            // ป้องกันขยายหน้าต่าง
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // ปรับขนาดตัวอักษรให้ใหญ่ขึ้น
            textBox1.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular);
            textBox2.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular);
        }

        private void label4_Click(object sender, EventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            // เปิดฟอร์มสมัครสมาชิก
            Form2 nextForm = new Form2();
            nextForm.Show();
            //this.Hide(); // ไม่ซ่อนหน้าล็อกอิน ถ้าต้องการสามารถเปิดคอมเมนต์
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Email = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (!string.IsNullOrEmpty(Email) && !string.IsNullOrEmpty(password))
            {
                string connectionString = "server=localhost;database=stock;user=root;password=;SslMode=none;";
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        // ตรวจสอบผู้ใช้
                        string query = "SELECT id, email FROM users WHERE email=@Email AND password=@Password";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Email", Email);
                            cmd.Parameters.AddWithValue("@Password", password);

                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    int customerId = Convert.ToInt32(reader["id"]);
                                    string emailDb = reader["email"].ToString();

                                    // บันทึก Session พร้อม CustomerId และ Email
                                    CustomerSession.Login(customerId, emailDb);

                                    MessageBox.Show("ล็อกอินสำเร็จ! ตอนนี้คุณสามารถสั่งซื้อสินค้าได้แล้ว 🎉",
                                                    "เข้าสู่ระบบสำเร็จ",
                                                    MessageBoxButtons.OK,
                                                    MessageBoxIcon.Information);
                                    this.DialogResult = DialogResult.OK;
                                    this.Close();
                                }
                                else
                                {
                                    MessageBox.Show("Email หรือ Password ไม่ถูกต้อง หรือยังไม่มีบัญชี",
                                                    "Error",
                                                    MessageBoxButtons.OK,
                                                    MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message,
                                        "Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบทุกช่อง",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void textBox2_TextChanged(object sender, EventArgs e) { }


        private void label1_Click(object sender, EventArgs e)
        {

        }
    }

}

