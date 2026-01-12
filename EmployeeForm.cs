using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project
{
    public partial class EmployeeForm : Form

    {
        private DataGridView dgvEmployees;
        private Button btnSave;
        private PictureBox picPreview;
        private DataTable employeeTable;

        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=stock;Integrated Security=True";

        public EmployeeForm()
        {
            // ตั้งค่าฟอร์ม
            this.Text = "จัดการพนักงาน";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            InitializeControls();

            // โหลดข้อมูลแบบ async เพื่อ UI ไม่ค้าง
            LoadEmployeeDataAsync();
        }

        private void InitializeControls()
        {
            // DataGridView
            dgvEmployees = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(740, 500),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = true,
                AllowUserToDeleteRows = true
            };
            dgvEmployees.SelectionChanged += DgvEmployees_SelectionChanged;
            dgvEmployees.CellDoubleClick += DgvEmployees_CellDoubleClick;
            this.Controls.Add(dgvEmployees);

            // ปุ่มบันทึก
            btnSave = new Button
            {
                Text = "บันทึกการเปลี่ยนแปลง",
                Location = new Point(20, 530),
                Size = new Size(200, 30)
            };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            // PictureBox แสดงรูปพนักงาน
            picPreview = new PictureBox
            {
                Location = new Point(780, 20),
                Size = new Size(180, 180),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            this.Controls.Add(picPreview);
        }

        private async void LoadEmployeeDataAsync()
        {
            dgvEmployees.DataSource = null;

            await Task.Run(() =>
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(
                            "SELECT Id, Username, FullName, Role, CreatedAt, UpdatedAt, Password, PicturePath, Salary FROM employees", conn);
                        DataTable dt = new DataTable();
                        int rows = adapter.Fill(dt);

                        dgvEmployees.Invoke(new Action(() =>
                        {
                            MessageBox.Show("Rows loaded: " + rows); // debug แสดงจำนวนแถวที่โหลด
                            employeeTable = dt;
                            dgvEmployees.DataSource = employeeTable;

                            dgvEmployees.Columns["Id"].ReadOnly = true;
                            dgvEmployees.Columns["CreatedAt"].ReadOnly = true;
                            dgvEmployees.Columns["UpdatedAt"].ReadOnly = true;
                            dgvEmployees.Columns["Password"].ReadOnly = true;
                        }));
                    }
                }
                catch (Exception ex)
                {
                    dgvEmployees.Invoke(new Action(() =>
                    {
                        MessageBox.Show("เกิดข้อผิดพลาดในการโหลดข้อมูล: " + ex.Message);
                    }));
                }
            });
        }

        private void DgvEmployees_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow != null)
            {
                string path = dgvEmployees.CurrentRow.Cells["PicturePath"].Value?.ToString();
                try
                {
                    picPreview.Image?.Dispose();
                    picPreview.Image = !string.IsNullOrEmpty(path) && File.Exists(path) ? Image.FromFile(path) : null;
                }
                catch
                {
                    picPreview.Image = null;
                }
            }
        }

        private void DgvEmployees_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvEmployees.Columns[e.ColumnIndex].Name == "PicturePath" && e.RowIndex >= 0)
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    dgvEmployees.Rows[e.RowIndex].Cells["PicturePath"].Value = ofd.FileName;
                    try
                    {
                        picPreview.Image?.Dispose();
                        picPreview.Image = Image.FromFile(ofd.FileName);
                    }
                    catch
                    {
                        picPreview.Image = null;
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(
                            "SELECT Id, Username, FullName, Role, CreatedAt, UpdatedAt, Password, PicturePath, Salary FROM employees", conn);
                        SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                        adapter.Update(employeeTable);

                        this.Invoke(new Action(() =>
                        {
                            MessageBox.Show("บันทึกข้อมูลเรียบร้อยแล้ว");
                        }));
                    }
                }
                catch (Exception ex)
                {
                    this.Invoke(new Action(() =>
                    {
                        MessageBox.Show("เกิดข้อผิดพลาดในการบันทึก: " + ex.Message);
                    }));
                }
            });
        }
    }
}
