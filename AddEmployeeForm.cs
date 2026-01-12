using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Drawing;

namespace project
{
    public partial class AddEmployeeForm : Form
    {
        private string connectionString = "server=localhost;database=stock;user=root;password=;SslMode=none;";

        private TextBox txtFullName, txtUsername, txtPassword, txtRole, txtSalary;
        private PictureBox pictureBox;
        private string selectedImagePath = null;

        public AddEmployeeForm()
        {
            InitializeComponent();
            this.Text = "เพิ่มพนักงานใหม่";
            this.Size = new System.Drawing.Size(420, 520);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblName = new Label { Text = "ชื่อ-สกุล", Top = 20, Left = 30, Width = 100 };
            txtFullName = new TextBox { Top = 20, Left = 130, Width = 230 };

            Label lblUser = new Label { Text = "Username", Top = 60, Left = 30, Width = 100 };
            txtUsername = new TextBox { Top = 60, Left = 130, Width = 230 };

            Label lblPass = new Label { Text = "Password", Top = 100, Left = 30, Width = 100 };
            txtPassword = new TextBox { Top = 100, Left = 130, Width = 230, PasswordChar = '*' };

            Label lblRole = new Label { Text = "ตำแหน่ง", Top = 140, Left = 30, Width = 100 };
            txtRole = new TextBox { Top = 140, Left = 130, Width = 230, Text = "staff" };

            Label lblSalary = new Label { Text = "เงินเดือน", Top = 180, Left = 30, Width = 100 };
            txtSalary = new TextBox { Top = 180, Left = 130, Width = 230, Text = "0.00" };

            pictureBox = new PictureBox
            {
                Top = 220,
                Left = 130,
                Width = 150,
                Height = 150,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = SystemIcons.Warning.ToBitmap()
            };

            Button btnChoosePic = new Button
            {
                Text = "เลือกรูปภาพ",
                Top = 380,
                Left = 130,
                Width = 150
            };
            btnChoosePic.Click += (s, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        selectedImagePath = ofd.FileName;
                        pictureBox.Image = Image.FromFile(ofd.FileName);
                    }
                }
            };

            Button btnSave = new Button
            {
                Text = "บันทึก",
                Top = 430,
                Left = 130,
                Width = 150,
                BackColor = Color.MediumSeaGreen,
                ForeColor = Color.White
            };
            btnSave.Click += BtnSave_Click;

            this.Controls.AddRange(new Control[]
            {
                lblName, txtFullName,
                lblUser, txtUsername,
                lblPass, txtPassword,
                lblRole, txtRole,
                lblSalary, txtSalary,
                pictureBox, btnChoosePic, btnSave
            });
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบถ้วน", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO employees (fullname, username, password, role, salary, picturepath) " +
                                 "VALUES (@fullname, @username, @password, @role, @salary, @pic)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@fullname", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@role", txtRole.Text);
                    cmd.Parameters.AddWithValue("@salary", decimal.Parse(txtSalary.Text));
                    cmd.Parameters.AddWithValue("@pic", selectedImagePath ?? "");

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("✅ เพิ่มพนักงานเรียบร้อยแล้ว!", "สำเร็จ");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message, "Error");
            }
        }
    }
}
