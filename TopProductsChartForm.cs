using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Windows.Forms.DataVisualization.Charting;

namespace project
{
    public class TopProductsChartForm : Form
    {
        private string connectionString = "server=localhost;user id=root;password=;database=stock;charset=utf8;";
        private Chart chart;
        private DataGridView dgv;
        private Label lblTitle;

        public TopProductsChartForm()
        {
            this.Text = "สินค้าขายดี 5 อันดับ";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 245);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // === Label Title ===
            lblTitle = new Label()
            {
                Dock = DockStyle.Top,
                Height = 40,
                Text = "สินค้าขายดี 5 อันดับ",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitle);

            // === Panel หลักแบ่ง 2 ส่วน ===
            TableLayoutPanel mainPanel = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1
            };
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 60)); // สำหรับ Chart
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 40)); // สำหรับ DataGridView
            this.Controls.Add(mainPanel);

            // === Chart แสดงสินค้าขายดี 5 อันดับ ===
            chart = new Chart()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            ChartArea area = new ChartArea("TopProductsArea")
            {
                BackColor = Color.White,
                AxisX =
                {
                    Title = "สินค้า",
                    TitleFont = new Font("Segoe UI", 11, FontStyle.Bold),
                    MajorGrid = { LineColor = Color.LightGray },
                    LabelStyle = { Font = new Font("Segoe UI", 10, FontStyle.Regular) }
                },
                AxisY =
                {
                    Title = "จำนวนขาย",
                    TitleFont = new Font("Segoe UI", 11, FontStyle.Bold),
                    MajorGrid = { LineColor = Color.LightGray },
                    LabelStyle = { Font = new Font("Segoe UI", 10, FontStyle.Regular) }
                }
            };
            chart.ChartAreas.Add(area);
            mainPanel.Controls.Add(chart, 0, 0);

            // === DataGridView แสดงรายละเอียด 5 อันดับ ===
            dgv = new DataGridView()
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.DarkSlateGray,
                ColumnHeadersDefaultCellStyle = { Font = new Font("Segoe UI", 11, FontStyle.Bold) },
                RowTemplate = { Height = 30 }
            };
            mainPanel.Controls.Add(dgv, 0, 1);

            LoadData();
        }

        private void LoadData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // === ดึงข้อมูลสินค้าขายดี 5 อันดับ ===
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT product_name AS 'สินค้า', SUM(quantity) AS 'จำนวนขาย' " +
                    "FROM order_items GROUP BY product_name ORDER BY SUM(quantity) DESC LIMIT 5", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // แสดงใน DataGridView
                dgv.DataSource = dt;

                // แสดงใน Chart
                chart.Series.Clear();
                Series series = new Series("จำนวนขาย")
                {
                    ChartType = SeriesChartType.Bar,
                    Color = Color.MediumSeaGreen,
                    IsValueShownAsLabel = true,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    LabelForeColor = Color.Black
                };

                foreach (DataRow row in dt.Rows)
                {
                    series.Points.AddXY(row["สินค้า"].ToString(), row["จำนวนขาย"]);
                }

                chart.Series.Add(series);
            }
        }
    }
}
