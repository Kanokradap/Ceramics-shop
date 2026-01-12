using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Windows.Forms.DataVisualization.Charting;

namespace project
{
    public class YearlySalesChartForm : Form
    {
        private string connectionString = "server=localhost;user id=root;password=;database=stock;charset=utf8;";
        private Chart chart;
        private Label lblTopProduct;

        public YearlySalesChartForm()
        {
            // === ตั้งค่าหน้าต่าง ===
            this.Text = "ยอดขายรายปี";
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
            ChartArea area = new ChartArea("YearlyArea")
            {
                BackColor = Color.White,
                AxisX =
                {
                    Title = "ปี",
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

            LoadData(); // โหลดข้อมูลเมื่อสร้างฟอร์ม
        }

        private void LoadData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // === กราฟยอดขายรายปี ===
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT YEAR(order_date) AS year, SUM(total_amount) AS total " +
                    "FROM orders GROUP BY YEAR(order_date) ORDER BY year ASC", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                chart.Series.Clear();
                Series series = new Series("ยอดขาย")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.OrangeRed,
                    IsValueShownAsLabel = true,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    LabelForeColor = Color.Black
                };

                // ปรับแกน X ให้แสดงปีหมุน
                chart.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
                chart.ChartAreas[0].AxisX.Interval = 1;
                chart.ChartAreas[0].AxisX.MajorGrid.Enabled = false;

                foreach (DataRow row in dt.Rows)
                {
                    string yearStr = row["year"].ToString();
                    double total = Convert.ToDouble(row["total"]);
                    series.Points.AddXY(yearStr, total);
                }

                chart.Series.Add(series);

                // === ดึงสินค้าขายดีที่สุดปีปัจจุบัน ===
                MySqlCommand cmdTop = new MySqlCommand(
                    "SELECT product_name, SUM(quantity) AS total_qty " +
                    "FROM order_items INNER JOIN orders ON order_items.order_id = orders.order_id " +
                    "WHERE YEAR(order_date) = YEAR(CURDATE()) " +
                    "GROUP BY product_name ORDER BY total_qty DESC LIMIT 1", conn);

                using (MySqlDataReader reader = cmdTop.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string productName = reader["product_name"].ToString();
                        int qty = Convert.ToInt32(reader["total_qty"]);
                        lblTopProduct.Text = $"สินค้าขายดีที่สุดปีนี้: {productName} ({qty} ชิ้น)";
                    }
                    else
                    {
                        lblTopProduct.Text = "ยังไม่มีการขายสินค้าในปีนี้";
                    }
                }
            }
        }
    }
}
