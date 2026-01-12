using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project
{
    public class EmployeeCardForm2 : Form
    {
        private FlowLayoutPanel panelCards;
        private string connectionString = @"server=localhost;database=stock;uid=myuser;pwd=mypassword;"; // เปลี่ยนตาม DB ของคุณ

        public EmployeeCardForm2()
        {
            this.Text = "จัดการพนักงาน (การ์ด)";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            panelCards = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(10),
                BackColor = Color.White
            };
            this.Controls.Add(panelCards);

            LoadEmployeesAsync();
        }

        private async void LoadEmployeesAsync()
        {
            panelCards.Controls.Clear();

            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();
                    SqlDataAdapter adapter = new SqlDataAdapter(
                        "SELECT Id, FullName, Role, PicturePath, Salary FROM employees", conn);
                    adapter.Fill(dt);
                }

                if (dt.Rows.Count == 0)
                {
                    Label lblEmpty = new Label
                    {
                        Text = "ยังไม่มีพนักงานในระบบ",
                        AutoSize = true,
                        Font = new Font("Segoe UI", 14, FontStyle.Bold),
                        ForeColor = Color.Gray,
                        Location = new Point(20, 20)
                    };
                    panelCards.Controls.Add(lblEmpty);
                    return;
                }

                foreach (DataRow row in dt.Rows)
                {
                    string id = row["Id"].ToString();
                    string name = row["FullName"].ToString();
                    string role = row["Role"].ToString();
                    string picPath = row["PicturePath"].ToString();
                    decimal salary = Convert.ToDecimal(row["Salary"]);

                    Panel card = CreateEmployeeCard(id, name, role, picPath, salary);

                    panelCards.Invoke(new Action(() =>
                    {
                        panelCards.Controls.Add(card);
                    }));

                    // โหลดรูปแบบ async
                    if (!string.IsNullOrEmpty(picPath) && File.Exists(picPath))
                    {
                        _ = Task.Run(() =>
                        {
                            try
                            {
                                Image img = Image.FromFile(picPath);
                                panelCards.Invoke(new Action(() =>
                                {
                                    PictureBox pb = (PictureBox)card.Controls[0];
                                    pb.Image?.Dispose();
                                    pb.Image = img;
                                }));
                            }
                            catch { /* skip ถ้ามีปัญหาไฟล์ */ }
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการโหลดพนักงาน: " + ex.Message);
            }
        }

        private Panel CreateEmployeeCard(string id, string name, string role, string picturePath, decimal salary)
        {
            Panel card = new Panel
            {
                Size = new Size(220, 300),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                BackColor = Color.WhiteSmoke
            };

            PictureBox pic = new PictureBox
            {
                Size = new Size(200, 150),
                Location = new Point(10, 10),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            if (!string.IsNullOrEmpty(picturePath) && File.Exists(picturePath))
            {
                pic.Image = Image.FromFile(picturePath);
            }

            Label lblName = new Label
            {
                Text = name,
                Location = new Point(10, 170),
                Width = 200,
                Height = 25,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            Label lblRole = new Label
            {
                Text = "ตำแหน่ง: " + role,
                Location = new Point(10, 195),
                Width = 200,
                Height = 25
            };

            Label lblSalary = new Label
            {
                Text = "เงินเดือน: " + salary.ToString("N2") + " บาท",
                Location = new Point(10, 220),
                Width = 200,
                Height = 25
            };

            Button btnChangePic = new Button
            {
                Text = "เปลี่ยนรูป",
                Location = new Point(10, 250),
                Size = new Size(200, 30),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnChangePic.Click += async (s, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            Image img = await Task.Run(() => Image.FromFile(ofd.FileName));
                            pic.Image?.Dispose();
                            pic.Image = img;

                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                                await conn.OpenAsync();
                                SqlCommand cmd = new SqlCommand(
                                    "UPDATE employees SET PicturePath=@pic WHERE Id=@id", conn);
                                cmd.Parameters.AddWithValue("@pic", ofd.FileName);
                                cmd.Parameters.AddWithValue("@id", id);
                                await cmd.ExecuteNonQueryAsync();
                            }
                            MessageBox.Show("เปลี่ยนรูปเรียบร้อย ✅");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message);
                        }
                    }
                }
            };

            card.Controls.AddRange(new Control[] { pic, lblName, lblRole, lblSalary, btnChangePic });
            return card;
        }
    }
}
