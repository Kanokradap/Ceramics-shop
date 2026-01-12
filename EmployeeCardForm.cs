using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project
{
    public partial class EmployeeCardForm : Form
    {
        private FlowLayoutPanel panelCards;
        private Button btnAddEmployee;
        private string connectionString = "server=localhost;database=stock;user=root;password=;SslMode=none;";
        private string imagesFolder;

        public EmployeeCardForm()
        {
            InitializeComponent();

            this.Text = "จัดการพนักงาน";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;

            imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "employee_images");
            Directory.CreateDirectory(imagesFolder);

            btnAddEmployee = new Button
            {
                Text = "➕ เพิ่มพนักงานใหม่",
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = Color.FromArgb(72, 149, 239),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAddEmployee.FlatAppearance.BorderSize = 0;
            btnAddEmployee.Click += BtnAddEmployee_Click;
            this.Controls.Add(btnAddEmployee);

            panelCards = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(12),
                BackColor = Color.White
            };
            this.Controls.Add(panelCards);
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            await LoadEmployeesAsync();
        }

        private async Task LoadEmployeesAsync()
        {
            panelCards.Controls.Clear();

            try
            {
                DataTable dt = new DataTable();
                using (var conn = new MySqlConnection(connectionString))
                {
                    await conn.OpenAsync();
                    using (var adapter = new MySqlDataAdapter(
                        "SELECT id, fullname, username, role, picturepath, salary FROM employees ORDER BY id", conn))
                    {
                        adapter.Fill(dt);
                    }
                }

                if (dt.Rows.Count == 0)
                {
                    panelCards.Controls.Add(new Label
                    {
                        Text = "ยังไม่มีพนักงานในระบบ",
                        AutoSize = true,
                        Font = new Font("Segoe UI", 14, FontStyle.Bold),
                        ForeColor = Color.Gray,
                        Padding = new Padding(20)
                    });
                    return;
                }

                foreach (DataRow row in dt.Rows)
                {
                    string id = row["id"].ToString();
                    string name = row["fullname"].ToString();
                    string username = row["username"].ToString();
                    string role = row["role"].ToString();
                    string picPath = row["picturepath"].ToString();
                    decimal salary = Convert.ToDecimal(row["salary"]);

                    panelCards.Controls.Add(CreateEmployeeCard(id, name, username, role, picPath, salary));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("โหลดข้อมูลไม่สำเร็จ: " + ex.Message);
            }
        }

        private Panel CreateEmployeeCard(string id, string name, string username, string role, string picPath, decimal salary)
        {
            Panel card = new Panel
            {
                Size = new Size(240, 380),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(12),
                BackColor = Color.WhiteSmoke
            };

            PictureBox pic = new PictureBox
            {
                Size = new Size(200, 160),
                Location = new Point(18, 12),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = File.Exists(picPath) ? Image.FromFile(picPath) : SystemIcons.Warning.ToBitmap()
            };

            Label lblName = new Label { Text = name, Location = new Point(12, 186), Width = 216, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            Label lblUser = new Label { Text = "User: " + username, Location = new Point(12, 210), Width = 216, ForeColor = Color.DimGray };
            Label lblRole = new Label { Text = "ตำแหน่ง: " + role, Location = new Point(12, 232), Width = 216 };
            Label lblSalary = new Label { Text = $"เงินเดือน: {salary:N2} บาท", Location = new Point(12, 254), Width = 216 };

            Button btnEdit = new Button
            {
                Text = "✏️ แก้ไข",
                Location = new Point(12, 290),
                Size = new Size(100, 36),
                BackColor = Color.FromArgb(135, 206, 250),
                FlatStyle = FlatStyle.Flat
            };
            btnEdit.Click += async (s, e) =>
            {
                using (var form = new AddEditEmployeeForm(connectionString, imagesFolder, id))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        await LoadEmployeesAsync();
                }
            };

            Button btnChangePic = new Button
            {
                Text = "📷 รูป",
                Location = new Point(130, 290),
                Size = new Size(46, 36),
                BackColor = Color.LightGray,
                FlatStyle = FlatStyle.Flat
            };
            btnChangePic.Click += async (s, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        string dest = CopyImageToFolder(ofd.FileName);
                        using (var conn = new MySqlConnection(connectionString))
                        {
                            await conn.OpenAsync();
                            var cmd = new MySqlCommand("UPDATE employees SET picturepath=@pic WHERE id=@id", conn);
                            cmd.Parameters.AddWithValue("@pic", dest);
                            cmd.Parameters.AddWithValue("@id", int.Parse(id));
                            await cmd.ExecuteNonQueryAsync();
                        }
                        pic.Image?.Dispose();
                        pic.Image = Image.FromFile(dest);
                    }
                }
            };

            Button btnDelete = new Button
            {
                Text = "🗑️ ลบ",
                Location = new Point(182, 290),
                Size = new Size(46, 36),
                BackColor = Color.IndianRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnDelete.Click += async (s, e) =>
            {
                if (MessageBox.Show($"คุณแน่ใจหรือไม่ที่จะลบ '{name}' ?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    using (var conn = new MySqlConnection(connectionString))
                    {
                        await conn.OpenAsync();
                        var cmd = new MySqlCommand("DELETE FROM employees WHERE id=@id", conn);
                        cmd.Parameters.AddWithValue("@id", int.Parse(id));
                        await cmd.ExecuteNonQueryAsync();
                    }
                    await LoadEmployeesAsync();
                }
            };

            card.Controls.AddRange(new Control[] { pic, lblName, lblUser, lblRole, lblSalary, btnEdit, btnChangePic, btnDelete });
            return card;
        }

        private string CopyImageToFolder(string sourcePath)
        {
            string fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(sourcePath);
            string dest = Path.Combine(imagesFolder, fileName);
            File.Copy(sourcePath, dest, true);
            return dest;
        }

        private async void BtnAddEmployee_Click(object sender, EventArgs e)
        {
            using (var form = new AddEditEmployeeForm(connectionString, imagesFolder))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    await LoadEmployeesAsync();
            }
        }
    }

    // ฟอร์มเพิ่ม/แก้ไข
    public class AddEditEmployeeForm : Form
    {
        private TextBox txtFullName, txtUsername, txtPassword, txtRole, txtSalary;
        private PictureBox pictureBox;
        private Button btnChoosePic, btnSave;
        private string connectionString, imagesFolder, editId, selectedImagePath;

        public AddEditEmployeeForm(string conn, string imgFolder, string id = null)
        {
            connectionString = conn;
            imagesFolder = imgFolder;
            editId = id;

            this.Text = id == null ? "เพิ่มพนักงานใหม่" : "แก้ไขข้อมูลพนักงาน";
            this.Size = new Size(420, 520);
            this.StartPosition = FormStartPosition.CenterParent;

            int L = 24, I = 140, T = 20, G = 40;

            Label lblFull = new Label { Text = "ชื่อ-สกุล:", Left = L, Top = T, Width = 100 };
            txtFullName = new TextBox { Left = I, Top = T - 4, Width = 220 };

            T += G; Label lblUser = new Label { Text = "Username:", Left = L, Top = T, Width = 100 };
            txtUsername = new TextBox { Left = I, Top = T - 4, Width = 220 };

            T += G; Label lblPass = new Label { Text = "Password:", Left = L, Top = T, Width = 100 };
            txtPassword = new TextBox { Left = I, Top = T - 4, Width = 220, PasswordChar = '*' };

            T += G; Label lblRole = new Label { Text = "ตำแหน่ง:", Left = L, Top = T, Width = 100 };
            txtRole = new TextBox { Left = I, Top = T - 4, Width = 220, Text = "staff" };

            T += G; Label lblSalary = new Label { Text = "เงินเดือน:", Left = L, Top = T, Width = 100 };
            txtSalary = new TextBox { Left = I, Top = T - 4, Width = 220, Text = "0.00" };

            T += G + 10;
            pictureBox = new PictureBox
            {
                Left = I,
                Top = T,
                Width = 160,
                Height = 160,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = SystemIcons.Warning.ToBitmap()
            };

            btnChoosePic = new Button { Text = "เลือกรูปภาพ", Left = I, Top = T + 170, Width = 160 };
            btnChoosePic.Click += BtnChoosePic_Click;

            btnSave = new Button
            {
                Text = "บันทึก",
                Left = I,
                Top = T + 210,
                Width = 160,
                BackColor = Color.MediumSeaGreen,
                ForeColor = Color.White
            };
            btnSave.Click += BtnSave_Click;

            Controls.AddRange(new Control[] {
                lblFull, txtFullName, lblUser, txtUsername,
                lblPass, txtPassword, lblRole, txtRole,
                lblSalary, txtSalary, pictureBox, btnChoosePic, btnSave
            });

            if (editId != null) _ = LoadEmployeeAsync(editId);
        }

        private void BtnChoosePic_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = ofd.FileName;
                    pictureBox.Image = Image.FromFile(selectedImagePath);
                }
            }
        }

        private async Task LoadEmployeeAsync(string id)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                await conn.OpenAsync();
                var cmd = new MySqlCommand("SELECT fullname, username, role, salary, picturepath FROM employees WHERE id=@id", conn);
                cmd.Parameters.AddWithValue("@id", int.Parse(id));
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        txtFullName.Text = reader["fullname"].ToString();
                        txtUsername.Text = reader["username"].ToString();
                        txtRole.Text = reader["role"].ToString();
                        txtSalary.Text = reader["salary"].ToString();
                        string pic = reader["picturepath"].ToString();
                        if (File.Exists(pic))
                            pictureBox.Image = Image.FromFile(pic);
                    }
                }
            }
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                (editId == null && string.IsNullOrWhiteSpace(txtPassword.Text)))
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบ");
                return;
            }

            string dbImage = null;
            if (!string.IsNullOrEmpty(selectedImagePath))
                dbImage = CopyImageToFolder(selectedImagePath);

            using (var conn = new MySqlConnection(connectionString))
            {
                await conn.OpenAsync();

                if (editId == null)
                {
                    var cmd = new MySqlCommand(
                        "INSERT INTO employees (fullname, username, password, role, salary, picturepath) VALUES (@n,@u,@p,@r,@s,@pic)", conn);
                    cmd.Parameters.AddWithValue("@n", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@r", txtRole.Text.Trim());
                    cmd.Parameters.AddWithValue("@s", decimal.TryParse(txtSalary.Text, out decimal sal) ? sal : 0);
                    cmd.Parameters.AddWithValue("@pic", dbImage ?? "");
                    await cmd.ExecuteNonQueryAsync();
                }
                else
                {
                    var cmd = new MySqlCommand(
                        "UPDATE employees SET fullname=@n, username=@u, role=@r, salary=@s, picturepath=@pic WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("@n", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@r", txtRole.Text.Trim());
                    cmd.Parameters.AddWithValue("@s", decimal.TryParse(txtSalary.Text, out decimal sal) ? sal : 0);
                    cmd.Parameters.AddWithValue("@pic", dbImage ?? "");
                    cmd.Parameters.AddWithValue("@id", int.Parse(editId));
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            MessageBox.Show("บันทึกข้อมูลสำเร็จ");
            DialogResult = DialogResult.OK;
            Close();
        }

        private string CopyImageToFolder(string src)
        {
            string dest = Path.Combine(imagesFolder, Guid.NewGuid().ToString("N") + Path.GetExtension(src));
            File.Copy(src, dest, true);
            return dest;
        }
    }
}
