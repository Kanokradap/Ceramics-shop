using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace project
{
    public partial class OrderForm : Form
    {
        private List<Order> orders;
        private DataGridView dgvOrders;
        private TextBox txtSearch;

        public OrderForm()
        {
            InitializeComponent();
            SetupUI();
            LoadOrders();
        }

        private void SetupUI()
        {
            this.Text = "🛒 จัดการคำสั่งซื้อ";
            this.Size = new Size(1200, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // 🔍 ช่องค้นหา
            Label lblSearch = new Label
            {
                Text = "ค้นหา (ชื่อหรือลำดับคำสั่งซื้อ):",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Top = 15,
                Left = 10
            };
            this.Controls.Add(lblSearch);

            txtSearch = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Width = 250,
                Top = 10,
                Left = 220
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;
            this.Controls.Add(txtSearch);

            dgvOrders = new DataGridView
            {
                Top = 45,
                Left = 10,
                Width = 1160,
                Height = 550,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 150 },
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };

            dgvOrders.CellValueChanged += DgvOrders_CellValueChanged;
            dgvOrders.CellFormatting += DgvOrders_CellFormatting;
            dgvOrders.DataError += (s, e) => { e.ThrowException = false; };

            this.Controls.Add(dgvOrders);
        }

        private void LoadOrders()
        {
            dgvOrders.Rows.Clear();
            dgvOrders.Columns.Clear();
            orders = new List<Order>();

            // สร้างคอลัมน์
            dgvOrders.Columns.Add("OrderId", "รหัสคำสั่งซื้อ");
            dgvOrders.Columns.Add("CustomerName", "ชื่อลูกค้า");

            DataGridViewImageColumn profileCol = new DataGridViewImageColumn
            {
                Name = "Profile",
                HeaderText = "รูปโปรไฟล์",
                ImageLayout = DataGridViewImageCellLayout.Zoom
            };
            dgvOrders.Columns.Add(profileCol);

            dgvOrders.Columns.Add("Products", "รายการสินค้า");

            DataGridViewImageColumn slipCol = new DataGridViewImageColumn
            {
                Name = "Slip",
                HeaderText = "สลิปชำระเงิน",
                ImageLayout = DataGridViewImageCellLayout.Zoom
            };
            dgvOrders.Columns.Add(slipCol);

            DataGridViewComboBoxColumn statusCol = new DataGridViewComboBoxColumn
            {
                Name = "Status",
                HeaderText = "สถานะ"
            };
            statusCol.Items.AddRange("ยังไม่อนุมัติ", "อนุมัติ");
            dgvOrders.Columns.Add(statusCol);

            LoadOrdersFromDatabase();
        }

        private void LoadOrdersFromDatabase()
        {
            string connStr = "server=localhost;database=stock;user=root;password=;SslMode=none;";
            using (var con = new MySqlConnection(connStr))
            {
                con.Open();

                string query = @"
            SELECT 
                o.order_id,
                o.status,
                o.slip_path,
                u.name AS customer_name,
                u.profile_image_path,
                i.product_name,
                i.quantity
            FROM orders o
            LEFT JOIN users u ON o.customer_id = u.id
            LEFT JOIN order_items i ON o.order_id = i.order_id
            WHERE o.status = 0
            ORDER BY o.order_id DESC";

                using (var cmd = new MySqlCommand(query, con))
                using (var reader = cmd.ExecuteReader())
                {
                    var orderDict = new Dictionary<int, Order>();

                    while (reader.Read())
                    {
                        int orderId = Convert.ToInt32(reader["order_id"]);

                        // ถ้ายังไม่มี order นี้ใน dictionary → สร้างใหม่
                        if (!orderDict.ContainsKey(orderId))
                        {
                            orderDict[orderId] = new Order
                            {
                                Id = orderId,
                                CustomerName = reader["customer_name"] != DBNull.Value ? reader["customer_name"].ToString() : "",
                                ProfileImagePath = reader["profile_image_path"] != DBNull.Value ? reader["profile_image_path"].ToString() : "",
                                SlipPath = reader["slip_path"] != DBNull.Value ? reader["slip_path"].ToString() : "",
                                Status = "ยังไม่อนุมัติ",
                                Items = new List<OrderItem>()
                            };
                        }

                        // ถ้ามีสินค้า → เพิ่มเข้า list ของ order นั้น
                        if (reader["product_name"] != DBNull.Value)
                        {
                            orderDict[orderId].Items.Add(new OrderItem
                            {
                                ProductName = reader["product_name"].ToString(),
                                Quantity = Convert.ToInt32(reader["quantity"])
                            });
                        }
                    }

                    orders = orderDict.Values.ToList();
                }
            }

            DisplayOrders(orders);
        }


        private void DisplayOrders(List<Order> ordersToDisplay)
        {
            dgvOrders.Rows.Clear();
            foreach (var order in ordersToDisplay)
                AddOrderRow(order);
        }

        private void AddOrderRow(Order order)
        {
            Image profileImg = null;
            if (!string.IsNullOrEmpty(order.ProfileImagePath) && File.Exists(order.ProfileImagePath))
                profileImg = Image.FromFile(order.ProfileImagePath);

            Image slipImg = null;
            if (!string.IsNullOrEmpty(order.SlipPath) && File.Exists(order.SlipPath))
                slipImg = Image.FromFile(order.SlipPath);

            string productList = "";
            foreach (var item in order.Items)
                productList += $"{item.ProductName} x{item.Quantity}\n";

            int rowIndex = dgvOrders.Rows.Add(order.Id, order.CustomerName, profileImg, productList, slipImg, order.Status);
            dgvOrders.Rows[rowIndex].Cells["Products"].ToolTipText = productList.Trim();
        }

        private void DgvOrders_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvOrders.Columns[e.ColumnIndex].Name == "Products" && e.Value != null)
                dgvOrders.Rows[e.RowIndex].Cells[e.ColumnIndex].ToolTipText = e.Value.ToString();
        }

        private void DgvOrders_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvOrders.Columns[e.ColumnIndex].Name != "Status") return;

            int orderId = Convert.ToInt32(dgvOrders.Rows[e.RowIndex].Cells["OrderId"].Value);
            string newStatus = dgvOrders.Rows[e.RowIndex].Cells["Status"].Value.ToString();

            string connStr = "server=localhost;database=stock;user=root;password=;SslMode=none;";
            using (var con = new MySqlConnection(connStr))
            {
                con.Open();
                string updateQuery = "UPDATE orders SET status=@status WHERE order_id=@orderId";
                using (var cmd = new MySqlCommand(updateQuery, con))
                {
                    int statusInt = newStatus == "อนุมัติ" ? 1 : 0;
                    cmd.Parameters.AddWithValue("@status", statusInt);
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    cmd.ExecuteNonQuery();
                }
            }

            // ลบแถวถ้าอนุมัติ
            if (newStatus == "อนุมัติ")
                dgvOrders.Rows.RemoveAt(e.RowIndex);
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();
            var filtered = orders.Where(o =>
                o.CustomerName.ToLower().Contains(keyword) ||
                o.Id.ToString().Contains(keyword)).ToList();

            DisplayOrders(filtered);
        }
    }
}
