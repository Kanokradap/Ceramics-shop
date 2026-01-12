using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace project
{
    public partial class UserProfileForm : Form
    {
        private string selectedImagePath = "";

        public UserProfileForm()
        {
            InitializeComponent();
            InitializeUI();
            LoadUserProfile();
            LoadPurchaseHistory();
        }

        private void InitializeUI()
        {
            this.Text = "User Profile";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // PictureBox
            PictureBox picProfile = new PictureBox
            {
                Name = "picProfile",
                Size = new Size(120, 120),
                Location = new Point(30, 30),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            this.Controls.Add(picProfile);

            // Change Picture Button
            Button btnChangePic = new Button
            {
                Text = "เปลี่ยนรูป",
                Location = new Point(30, 160),
                Width = 120
            };
            btnChangePic.Click += BtnChangePic_Click;
            this.Controls.Add(btnChangePic);

            // Labels & TextBoxes
            Label lblName = new Label { Text = "ชื่อ:", Location = new Point(180, 30), AutoSize = true };
            TextBox txtName = new TextBox { Name = "txtName", Location = new Point(250, 25), Width = 200 };

            Label lblEmail = new Label { Text = "อีเมล:", Location = new Point(180, 70), AutoSize = true };
            TextBox txtEmail = new TextBox { Name = "txtEmail", Location = new Point(250, 65), Width = 200, ReadOnly = true };

            Label lblTel = new Label { Text = "เบอร์โทร:", Location = new Point(180, 110), AutoSize = true };
            TextBox txtTel = new TextBox { Name = "txtTel", Location = new Point(250, 105), Width = 200 };

            this.Controls.AddRange(new Control[] { lblName, txtName, lblEmail, txtEmail, lblTel, txtTel });

            // Save Button
            Button btnSave = new Button { Text = "บันทึก", Location = new Point(250, 150), Width = 100 };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            // Purchase History Label
            Label lblHistory = new Label
            {
                Text = "ประวัติการสั่งซื้อสินค้า",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(30, 200),
                AutoSize = true
            };
            this.Controls.Add(lblHistory);

            // Orders DataGridView
            DataGridView dgvOrders = new DataGridView
            {
                Name = "dgvOrders",
                Location = new Point(30, 230),
                Size = new Size(820, 300),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dgvOrders);
        }

        private void LoadUserProfile()
        {
            int userId = CustomerSession.CustomerId;
            User user = DatabaseHelper.GetUserById(userId);

            if (user != null)
            {
                this.Controls["txtName"].Text = user.Name;
                this.Controls["txtEmail"].Text = user.Email;
                this.Controls["txtTel"].Text = user.TelephoneNumber;

                if (!string.IsNullOrEmpty(user.ProfileImagePath) && File.Exists(user.ProfileImagePath))
                    ((PictureBox)this.Controls["picProfile"]).Image = Image.FromFile(user.ProfileImagePath);
            }
        }

        private void LoadPurchaseHistory()
        {
            DataGridView dgv = (DataGridView)this.Controls["dgvOrders"];
            dgv.Columns.Clear();

            // สร้างคอลัมน์หลัก (ไม่มีสถานะ)
            dgv.Columns.Add("OrderID", "รหัสคำสั่งซื้อ");
            dgv.Columns.Add("OrderDate", "วันที่สั่งซื้อ");
            dgv.Columns.Add("TotalAmount", "ยอดรวม (฿)");
            dgv.Columns.Add("DeliveryAddress", "ที่อยู่จัดส่ง");
            dgv.Columns.Add("Items", "รายการสินค้า");

            int userId = CustomerSession.CustomerId;

            using (var con = new MySqlConnection("server=localhost;database=stock;user=root;password=;SslMode=none;"))
            {
                con.Open();
                string query = @"SELECT o.order_id, o.order_date, o.total_amount, o.DeliveryAddress
                                 FROM orders o
                                 WHERE o.customer_id=@CustomerId
                                 ORDER BY o.order_date DESC";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerId", userId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dtOrders = new DataTable();
                        dtOrders.Load(reader);

                        foreach (DataRow row in dtOrders.Rows)
                        {
                            int orderId = Convert.ToInt32(row["order_id"]);
                            string itemsText = "";

                            // ดึงสินค้าในแต่ละคำสั่งซื้อ
                            using (var cmdItems = new MySqlCommand("SELECT product_name, quantity, price FROM order_items WHERE order_id=@OrderId", con))
                            {
                                cmdItems.Parameters.AddWithValue("@OrderId", orderId);
                                using (MySqlDataReader itemsReader = cmdItems.ExecuteReader())
                                {
                                    while (itemsReader.Read())
                                    {
                                        string productName = itemsReader["product_name"].ToString();
                                        int qty = Convert.ToInt32(itemsReader["quantity"]);
                                        decimal price = Convert.ToDecimal(itemsReader["price"]);
                                        itemsText += $"{productName} x{qty} ({price:N2}฿)\n";
                                    }
                                }
                            }

                            dgv.Rows.Add(
                                orderId,
                                Convert.ToDateTime(row["order_date"]).ToString("yyyy-MM-dd"),
                                Convert.ToDecimal(row["total_amount"]).ToString("N2"),
                                row["DeliveryAddress"].ToString(),
                                itemsText.Trim()
                            );
                        }
                    }
                }
            }

            dgv.RowsDefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void BtnChangePic_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = ofd.FileName;
                ((PictureBox)this.Controls["picProfile"]).Image = Image.FromFile(selectedImagePath);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            int userId = CustomerSession.CustomerId;
            User user = new User
            {
                Id = userId,
                Name = this.Controls["txtName"].Text,
                TelephoneNumber = this.Controls["txtTel"].Text,
                ProfileImagePath = selectedImagePath
            };

            DatabaseHelper.UpdateUserProfile(user);
            MessageBox.Show("บันทึกข้อมูลเรียบร้อย ✅");
            LoadUserProfile();
        }
    }
}
