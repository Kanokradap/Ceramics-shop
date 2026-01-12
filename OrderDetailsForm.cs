using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace project
{
    public partial class OrderDetailsForm : Form
    {
        private int orderId;

        public OrderDetailsForm(int orderId)
        {
            this.orderId = orderId;
            InitializeComponent();
            InitializeUI();
            LoadOrderDetails();
        }

        private void InitializeUI()
        {
            this.Text = $"รายละเอียดคำสั่งซื้อ #{orderId}";
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterParent;

            DataGridView dgvItems = new DataGridView
            {
                Name = "dgvItems",
                Location = new Point(10, 10),
                Size = new Size(560, 340),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dgvItems);
        }

        private void LoadOrderDetails()
        {
            DataGridView dgv = (DataGridView)this.Controls["dgvItems"];
            dgv.Columns.Clear();
            dgv.Columns.Add("ProductName", "สินค้า");
            dgv.Columns.Add("Quantity", "จำนวน");
            dgv.Columns.Add("Price", "ราคา (฿)");
            dgv.Columns.Add("Total", "รวม (฿)");

            using (var con = new MySqlConnection("server=localhost;database=stock;user=root;password=;SslMode=none;"))
            {
                con.Open();
                string query = "SELECT product_name, quantity, price FROM order_items WHERE order_id=@OrderId";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                MySqlDataReader reader = cmd.ExecuteReader();
                dgv.Rows.Clear();
                while (reader.Read())
                {
                    int qty = Convert.ToInt32(reader["quantity"]);
                    decimal price = Convert.ToDecimal(reader["price"]);
                    dgv.Rows.Add(reader["product_name"], qty, price.ToString("N2"), (qty * price).ToString("N2"));
                }
                reader.Close();
            }
        }
    }
}
