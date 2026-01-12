using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace project
{
    public class TopProductsForm : Form
    {
        private string connectionString = "server=localhost;user id=root;password=;database=stock;charset=utf8;";
        private Chart chart;
        private Label lblTopProduct;
        private ComboBox cboDay, cboMonth, cboYear, cboViewMode;

        public TopProductsForm()
        {
            this.Text = "สินค้าขายดีที่สุด";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 245, 230);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            TableLayoutPanel mainPanel = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1
            };
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.Controls.Add(mainPanel);

            FlowLayoutPanel panelPickers = new FlowLayoutPanel()
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(10),
                AutoSize = true
            };

            cboDay = new ComboBox { Width = 60, DropDownStyle = ComboBoxStyle.DropDownList };
            cboMonth = new ComboBox { Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cboYear = new ComboBox { Width = 80, DropDownStyle = ComboBoxStyle.DropDownList };
            cboViewMode = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            string[] months = { "ม.ค", "ก.พ", "มี.ค", "เม.ย", "พ.ค", "มิ.ย", "ก.ค", "ส.ค", "ก.ย", "ต.ค", "พ.ย", "ธ.ค" };
            cboMonth.Items.AddRange(months);
            cboMonth.SelectedIndex = DateTime.Today.Month - 1;

            int currentYear = DateTime.Today.Year + 543;
            for (int y = currentYear; y >= currentYear - 5; y--) cboYear.Items.Add(y);
            cboYear.SelectedIndex = 0;

            cboViewMode.Items.AddRange(new string[] { "รายวัน", "รายเดือน", "รายปี" });
            cboViewMode.SelectedIndex = 0;

            cboDay.SelectedIndexChanged += (s, e) => LoadData();
            cboMonth.SelectedIndexChanged += (s, e) => { UpdateDays(); LoadData(); };
            cboYear.SelectedIndexChanged += (s, e) => { UpdateDays(); LoadData(); };
            cboViewMode.SelectedIndexChanged += (s, e) => LoadData();

            panelPickers.Controls.Add(new Label { Text = "วัน:", AutoSize = true, Padding = new Padding(0, 8, 5, 0) });
            panelPickers.Controls.Add(cboDay);
            panelPickers.Controls.Add(new Label { Text = "เดือน:", AutoSize = true, Padding = new Padding(10, 8, 5, 0) });
            panelPickers.Controls.Add(cboMonth);
            panelPickers.Controls.Add(new Label { Text = "ปี พ.ศ:", AutoSize = true, Padding = new Padding(10, 8, 5, 0) });
            panelPickers.Controls.Add(cboYear);
            panelPickers.Controls.Add(new Label { Text = "ดูแบบ:", AutoSize = true, Padding = new Padding(10, 8, 5, 0) });
            panelPickers.Controls.Add(cboViewMode);

            mainPanel.Controls.Add(panelPickers, 0, 0);

            lblTopProduct = new Label()
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                TextAlign = ContentAlignment.MiddleCenter,
                Text = "กำลังโหลดข้อมูล..."
            };
            mainPanel.Controls.Add(lblTopProduct, 0, 1);

            chart = new Chart()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            ChartArea area = new ChartArea("Area")
            {
                BackColor = Color.White,
                AxisX =
                {
                    Title = "สินค้า",
                    MajorGrid = { LineColor = Color.LightGray },
                    LabelStyle = { Font = new Font("Segoe UI", 10, FontStyle.Regular) },
                    Interval = double.NaN,
                    IsMarginVisible = true
                },
                AxisY =
                {
                    Title = "จำนวนขาย (ชิ้น)",
                    MajorGrid = { LineColor = Color.LightGray },
                    LabelStyle = { Font = new Font("Segoe UI", 10, FontStyle.Regular) },
                    IsStartedFromZero = true
                },
                AxisY2 =
                {
                    Title = "ยอดขาย (฿)",
                    MajorGrid = { LineColor = Color.LightGray },
                    LabelStyle = { Font = new Font("Segoe UI", 10, FontStyle.Regular) },
                    Enabled = AxisEnabled.True,
                    IsStartedFromZero = true
                },
                InnerPlotPosition = new ElementPosition(10, 10, 85, 80)
            };
            chart.ChartAreas.Add(area);
            mainPanel.Controls.Add(chart, 0, 2);

            UpdateDays();
            LoadData();
        }

        private void UpdateDays()
        {
            if (cboYear.SelectedItem == null) return;

            int selectedYear = int.Parse(cboYear.SelectedItem.ToString()) - 543;
            int selectedMonth = cboMonth.SelectedIndex + 1;
            int daysInMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);
            int previousDay = cboDay.SelectedIndex + 1;

            cboDay.Items.Clear();
            for (int i = 1; i <= daysInMonth; i++)
                cboDay.Items.Add(i);

            cboDay.SelectedIndex = previousDay <= daysInMonth ? previousDay - 1 : daysInMonth - 1;
        }

        private void LoadData()
        {
            if (cboYear.SelectedItem == null || cboMonth.SelectedIndex < 0) return;

            string viewMode = cboViewMode.SelectedItem.ToString();
            int month = cboMonth.SelectedIndex + 1;
            int year = int.Parse(cboYear.SelectedItem.ToString()) - 543;

            if (viewMode == "รายวัน")
            {
                if (cboDay.SelectedItem == null) return;
                int day = cboDay.SelectedIndex + 1;
                LoadDailyData(year, month, day);
            }
            else if (viewMode == "รายเดือน")
            {
                LoadMonthlyData(year, month);
            }
            else if (viewMode == "รายปี")
            {
                LoadYearlyData(year);
            }
        }

        private void LoadDailyData(int year, int month, int day)
        {
            DateTime start = new DateTime(year, month, day);
            DateTime end = start.AddDays(1);
            LoadChartAndLabel(start, end, "วันนี้");
        }

        private void LoadMonthlyData(int year, int month)
        {
            chart.Series.Clear();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sqlDaily = @"
                    SELECT DAY(order_date) AS day, SUM(quantity * price) AS total_amount
                    FROM order_items
                    INNER JOIN orders ON order_items.order_id = orders.order_id
                    WHERE YEAR(order_date) = @year AND MONTH(order_date) = @month
                    GROUP BY DAY(order_date)
                    ORDER BY DAY(order_date)";

                DataTable dtDaily = new DataTable();
                using (MySqlCommand cmd = new MySqlCommand(sqlDaily, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    new MySqlDataAdapter(cmd).Fill(dtDaily);
                }

                string sqlTop = @"
                    SELECT product_name, SUM(quantity) AS total_qty, SUM(quantity * price) AS total_amount
                    FROM order_items
                    INNER JOIN orders ON order_items.order_id = orders.order_id
                    WHERE YEAR(order_date) = @year AND MONTH(order_date) = @month
                    GROUP BY product_name
                    ORDER BY total_qty DESC
                    LIMIT 1";

                DataTable dtTop = new DataTable();
                using (MySqlCommand cmd = new MySqlCommand(sqlTop, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    new MySqlDataAdapter(cmd).Fill(dtTop);
                }

                decimal totalSales = dtDaily.AsEnumerable()
                    .Sum(r => r.Field<decimal?>("total_amount") ?? 0);

                lblTopProduct.Text = dtTop.Rows.Count > 0
     ? $"สินค้าขายดีที่สุดเดือน {month}/{year + 543}: {dtTop.Rows[0]["product_name"]} " +
       $"({(dtTop.Rows[0]["total_qty"] != DBNull.Value ? Convert.ToInt32(dtTop.Rows[0]["total_qty"]) : 0)} ชิ้น / " +
       $"฿{(dtTop.Rows[0]["total_amount"] != DBNull.Value ? Convert.ToDecimal(dtTop.Rows[0]["total_amount"]) : 0):N0})\n" +
       $"ยอดขายรวมเดือน: ฿{totalSales:N0}"
     : $"ยังไม่มีการขายเดือน {month}/{year + 543}\nยอดขายรวมเดือน: ฿{totalSales:N0}";


                Series seriesAmount = new Series("ยอดขาย (฿)")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.DarkBlue,
                    IsValueShownAsLabel = true
                };

                int daysInMonth = DateTime.DaysInMonth(year, month);
                for (int day = 1; day <= daysInMonth; day++)
                {
                    DataRow[] rows = dtDaily.Select($"day = {day}");
                    decimal amount = rows.Length > 0 ? rows[0].Field<decimal?>("total_amount") ?? 0 : 0;
                    int idx = seriesAmount.Points.AddXY(day, (double)amount);
                    seriesAmount.Points[idx].AxisLabel = day.ToString();
                }

                chart.Series.Add(seriesAmount);

                var area = chart.ChartAreas[0];
                double maxAmount = seriesAmount.Points.Count > 0 ? seriesAmount.Points.Cast<DataPoint>().Max(p => p.YValues[0]) : 100;
                area.AxisY.Minimum = 0;
                area.AxisY.Maximum = maxAmount * 1.1;
                area.AxisY2.Enabled = AxisEnabled.False;
                area.AxisX.Title = "วัน";
                area.AxisY.Title = "ยอดขาย (฿)";
            }
        }

        private void LoadYearlyData(int year)
        {
            chart.Series.Clear();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sqlMonthly = @"
                    SELECT MONTH(order_date) AS month, SUM(quantity) AS total_qty, SUM(quantity * price) AS total_amount
                    FROM order_items
                    INNER JOIN orders ON order_items.order_id = orders.order_id
                    WHERE YEAR(order_date) = @year
                    GROUP BY MONTH(order_date)
                    ORDER BY MONTH(order_date)";

                DataTable dtMonthly = new DataTable();
                using (MySqlCommand cmd = new MySqlCommand(sqlMonthly, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    new MySqlDataAdapter(cmd).Fill(dtMonthly);
                }

                string sqlTop = @"
                    SELECT product_name, SUM(quantity) AS total_qty, SUM(quantity * price) AS total_amount
                    FROM order_items
                    INNER JOIN orders ON order_items.order_id = orders.order_id
                    WHERE YEAR(order_date) = @year
                    GROUP BY product_name
                    ORDER BY total_qty DESC
                    LIMIT 1";

                DataTable dtTop = new DataTable();
                using (MySqlCommand cmd = new MySqlCommand(sqlTop, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    new MySqlDataAdapter(cmd).Fill(dtTop);
                }

                decimal totalSales = dtMonthly.AsEnumerable()
    .Sum(r => r["total_amount"] != DBNull.Value ? Convert.ToDecimal(r["total_amount"]) : 0);

                int totalQty = dtMonthly.AsEnumerable()
    .Sum(r => r["total_qty"] != DBNull.Value ? Convert.ToInt32(r["total_qty"]) : 0);

                lblTopProduct.Text = dtTop.Rows.Count > 0
                    ? $"สินค้าขายดีที่สุดปี {year + 543}: {dtTop.Rows[0]["product_name"]} " +
                      $"({(dtTop.Rows[0]["total_qty"] != DBNull.Value ? Convert.ToInt32(dtTop.Rows[0]["total_qty"]) : 0)} ชิ้น / " +
                      $"฿{(dtTop.Rows[0]["total_amount"] != DBNull.Value ? Convert.ToDecimal(dtTop.Rows[0]["total_amount"]) : 0):N0})\n" +
                      $"ยอดขายรวมปี: {totalQty} ชิ้น / ฿{totalSales:N0}"
                    : $"ยังไม่มีการขายปี {year + 543}\nยอดขายรวมปี: {totalQty} ชิ้น / ฿{totalSales:N0}";

                Series seriesQty = new Series("จำนวนขาย")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.DarkGreen,
                    IsValueShownAsLabel = true
                };

                Series seriesAmount = new Series("ยอดขาย (฿)")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.DarkBlue,
                    IsValueShownAsLabel = true,
                    YAxisType = AxisType.Secondary
                };

                string[] monthNames = { "ม.ค", "ก.พ", "มี.ค", "เม.ย", "พ.ค", "มิ.ย", "ก.ค", "ส.ค", "ก.ย", "ต.ค", "พ.ย", "ธ.ค" };
                for (int m = 1; m <= 12; m++)
                {
                    DataRow[] rows = dtMonthly.Select($"month = {m}");

                    int qty = 0;
                    decimal amount = 0;

                    if (rows.Length > 0)
                    {
                        if (rows[0]["total_qty"] != DBNull.Value)
                            qty = Convert.ToInt32(rows[0]["total_qty"]);  // แปลงจาก long เป็น int
                        if (rows[0]["total_amount"] != DBNull.Value)
                            amount = Convert.ToDecimal(rows[0]["total_amount"]);
                    }

                    int idxQty = seriesQty.Points.AddXY(m, qty);
                    int idxAmt = seriesAmount.Points.AddXY(m, (double)amount);

                    seriesQty.Points[idxQty].AxisLabel = monthNames[m - 1];
                    seriesAmount.Points[idxAmt].AxisLabel = monthNames[m - 1];
                }


                chart.Series.Add(seriesQty);
                chart.Series.Add(seriesAmount);

                var area = chart.ChartAreas[0];
                double maxQty = seriesQty.Points.Count > 0 ? seriesQty.Points.Cast<DataPoint>().Max(p => p.YValues[0]) : 10;
                double maxAmount = seriesAmount.Points.Count > 0 ? seriesAmount.Points.Cast<DataPoint>().Max(p => p.YValues[0]) : 1000;

                area.AxisY.Minimum = 0;
                area.AxisY.Maximum = maxQty * 1.1;
                area.AxisY2.Minimum = 0;
                area.AxisY2.Maximum = maxAmount * 1.1;
                area.AxisY2.Enabled = AxisEnabled.True;

                area.AxisX.Title = "เดือน";
                area.AxisY.Title = "จำนวนขาย (ชิ้น)";
                area.AxisY2.Title = "ยอดขาย (฿)";
            }
        }

        private void LoadChartAndLabel(DateTime start, DateTime end, string rangeLabel)
        {
            chart.Series.Clear();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sqlTop5 = @"
                    SELECT product_name, SUM(quantity) AS total_qty, SUM(quantity * price) AS total_amount
                    FROM order_items
                    INNER JOIN orders ON order_items.order_id = orders.order_id
                    WHERE order_date >= @start AND order_date < @end
                    GROUP BY product_name
                    ORDER BY total_qty DESC
                    LIMIT 5";

                DataTable dtTop5 = new DataTable();
                using (MySqlCommand cmd = new MySqlCommand(sqlTop5, conn))
                {
                    cmd.Parameters.Add("@start", MySqlDbType.DateTime).Value = start;
                    cmd.Parameters.Add("@end", MySqlDbType.DateTime).Value = end;
                    new MySqlDataAdapter(cmd).Fill(dtTop5);
                }

                decimal totalSales = 0;
                string sqlTotal = @"
                    SELECT SUM(quantity * price)
                    FROM order_items
                    INNER JOIN orders ON order_items.order_id = orders.order_id
                    WHERE order_date >= @start AND order_date < @end";

                using (MySqlCommand cmdTotal = new MySqlCommand(sqlTotal, conn))
                {
                    cmdTotal.Parameters.Add("@start", MySqlDbType.DateTime).Value = start;
                    cmdTotal.Parameters.Add("@end", MySqlDbType.DateTime).Value = end;
                    object result = cmdTotal.ExecuteScalar();
                    totalSales = (result != DBNull.Value && result != null) ? Convert.ToDecimal(result) : 0;
                }

                lblTopProduct.Text = dtTop5.Rows.Count > 0
      ? $"สินค้าขายดีที่สุด ({rangeLabel}): {dtTop5.Rows[0]["product_name"]} " +
        $"({(dtTop5.Rows[0]["total_qty"] != DBNull.Value ? Convert.ToInt32(dtTop5.Rows[0]["total_qty"]) : 0)} ชิ้น / " +
        $"฿{(dtTop5.Rows[0]["total_amount"] != DBNull.Value ? Convert.ToDecimal(dtTop5.Rows[0]["total_amount"]) : 0):N0})\n" +
        $"ยอดขายรวม {rangeLabel}: ฿{totalSales:N0}"
      : $"ยังไม่มีการขายสินค้าใน {rangeLabel}\nยอดขายรวม {rangeLabel}: ฿{totalSales:N0}";


                Series seriesQty = new Series("จำนวนขาย")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.DarkGreen,
                    IsValueShownAsLabel = true
                };

                Series seriesAmount = new Series("ยอดขาย (฿)")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.DarkBlue,
                    IsValueShownAsLabel = true,
                    YAxisType = AxisType.Secondary
                };

                foreach (DataRow row in dtTop5.Rows)
                {
                    string productName = row["product_name"].ToString();

                    // ปลอดภัยต่อ DBNull และชนิดข้อมูล MySQL
                    int qty = row["total_qty"] != DBNull.Value ? Convert.ToInt32(row["total_qty"]) : 0;
                    double amount = row["total_amount"] != DBNull.Value ? Convert.ToDouble(row["total_amount"]) : 0;

                    int idxQty = seriesQty.Points.AddXY(productName, qty);
                    int idxAmt = seriesAmount.Points.AddXY(productName, amount);
                    seriesQty.Points[idxQty].AxisLabel = productName;
                    seriesAmount.Points[idxAmt].AxisLabel = productName;
                }


                chart.Series.Add(seriesQty);
                chart.Series.Add(seriesAmount);

                var area = chart.ChartAreas[0];
                area.AxisX.Interval = double.NaN;
                area.AxisY.Minimum = 0;
                area.AxisY.Maximum = seriesQty.Points.Count > 0 ? seriesQty.Points.Cast<DataPoint>().Max(p => p.YValues[0]) * 1.2 : 10;
                area.AxisY2.Minimum = 0;
                area.AxisY2.Maximum = seriesAmount.Points.Count > 0 ? seriesAmount.Points.Cast<DataPoint>().Max(p => p.YValues[0]) * 1.2 : 1000;
                area.AxisY2.Enabled = AxisEnabled.True;
            }
        }
    }
}
