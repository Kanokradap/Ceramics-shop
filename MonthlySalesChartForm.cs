using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Windows.Forms.DataVisualization.Charting;

namespace project
{
    public class MonthlySalesChartForm : Form
    {
        private string connectionString = "server=localhost;user id=root;password=;database=stock;charset=utf8;";
        private Chart chart;
        private Label lblTopProduct;

        public MonthlySalesChartForm()
        {
            // === ตั้งค่าหน้าต่าง ===
            this.Text = "ยอดขายรายเดือน (ปีปัจจุบัน)";
            this.Size = new Size(700, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 245);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // === Panel หลัก ===
            TableLayoutPanel mainPanel = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1
            };
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); // สำหรับ Label สรุป
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // สำหรับ Chart
            this.Controls.Add(mainPanel);

            // === Label สรุปสินค้าขายดี ===
            lblTopProduct = new Label()
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                TextAlign = ContentAlignment.MiddleCenter,
                Text = "กำลังโหลดข้อมูล..."
            };
            mainPanel.Controls.Add(lblTopProduct, 0, 0);

            // === Chart ===
            chart = new Chart()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            ChartArea area = new ChartArea("MonthlyArea")
            {
                BackColor = Color.White,
                AxisX =
                {
                    Title = "เดือน",
                    MajorGrid = { LineColor = Color.LightGray },
                    LabelStyle = { Font = new Font("Segoe UI", 10, FontStyle.Regular) }
                },
                AxisY =
                {
                    Title = "ยอดขาย (บาท)",
                    MajorGrid = { LineColor = Color.LightGray },
                    LabelStyle = { Font = new Font("Segoe UI", 10, FontStyle.Regular) }
                }
            };
            chart.ChartAreas.Add(area);
            mainPanel.Controls.Add(chart, 0, 1);

            LoadData();
        }

        private void LoadData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // === กราฟยอดขายรายเดือน ปีปัจจุบัน ===
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT MONTH(order_date) AS เดือน, SUM(total_amount) AS ยอดขาย " +
                    "FROM orders WHERE YEAR(order_date)=YEAR(CURDATE()) GROUP BY MONTH(order_date)", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                chart.Series.Clear();
                Series series = new Series("ยอดขาย")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.MediumSlateBlue,
                    IsValueShownAsLabel = true,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    LabelForeColor = Color.Black
                };

                foreach (DataRow row in dt.Rows)
                {
                    series.Points.AddXY("เดือน " + row["เดือน"], row["ยอดขาย"]);
                }

                chart.Series.Add(series);

                // === ดึงสินค้าขายดีที่สุดเดือนนี้ ===
                MySqlCommand cmdTop = new MySqlCommand(
                    "SELECT product_name, SUM(quantity) AS total_qty " +
                    "FROM order_items INNER JOIN orders ON order_items.order_id = orders.order_id " +
                    "WHERE MONTH(order_date) = MONTH(CURDATE()) AND YEAR(order_date) = YEAR(CURDATE()) " +
                    "GROUP BY product_name ORDER BY total_qty DESC LIMIT 1", conn);

                using (MySqlDataReader reader = cmdTop.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string productName = reader["product_name"].ToString();
                        int qty = Convert.ToInt32(reader["total_qty"]);
                        lblTopProduct.Text = $"สินค้าขายดีที่สุดเดือนนี้: {productName} ({qty} ชิ้น)";
                    }
                    else
                    {
                        lblTopProduct.Text = "ยังไม่มีการขายสินค้าในเดือนนี้";
                    }
                }
            }
        }
    }
}
