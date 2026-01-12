using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace project
{
    public partial class AdminForm : Form
    {
        private List<MenuItem> items = new List<MenuItem>();
        private MenuItem selectedItem;

        private TextBox txtName, txtPrice, txtQuantity, txtCategory, txtImagePath;
        private TextBox txtSearch;
        private PictureBox picBox;
        private Button btnBrowse, btnAdd, btnUpdate, btnDelete, btnEmployees, btnSales, btnOrders;
        private Label lblTitle;
        private DataGridView dgvProducts;
        private List<CategoryItem> categories = new List<CategoryItem>();




        public AdminForm()
        {
            SetupUI();
            LoadMenuItems();
        }

        private void SetupUI()
        {
            this.Text = "🍶 Admin Panel";
            this.BackColor = ColorTranslator.FromHtml("#F0E6DA");
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title
            lblTitle = new Label()
            {
                Text = "ระบบจัดการร้าน",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#4F6815"),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            this.Controls.Add(lblTitle);

            // Top Buttons (พนักงาน, ยอดขาย, จัดการ Order) - เล็กลงและเรียงเป็นระเบียบ
            int topBtnY = 60;
            int topBtnWidth = 120, topBtnHeight = 40, topBtnSpacing = 10;
            btnEmployees = CreateButton("พนักงาน", 20, topBtnY, topBtnWidth, topBtnHeight);
            btnSales = CreateButton("ยอดขาย", 20 + topBtnWidth + topBtnSpacing, topBtnY, topBtnWidth, topBtnHeight);
            btnOrders = CreateButton("จัดการ Order", 20 + 2 * (topBtnWidth + topBtnSpacing), topBtnY, topBtnWidth, topBtnHeight);

            btnEmployees.Click += BtnEmployees_Click;
            btnSales.Click += BtnSales_Click;
            btnOrders.Click += BtnOrders_Click;

            this.Controls.AddRange(new Control[] { btnEmployees, btnSales, btnOrders });

            // Search box
            txtSearch = new TextBox()
            {
                Location = new Point(20, topBtnY + 60),
                Size = new Size(350, 30),
                ForeColor = Color.Gray,
                Text = "🔍 ค้นหาสินค้า..."
            };
            txtSearch.GotFocus += (s, e) =>
            {
                if (txtSearch.Text == "🔍 ค้นหาสินค้า...")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                }
            };
            txtSearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "🔍 ค้นหาสินค้า...";
                    txtSearch.ForeColor = Color.Gray;
                }
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;
            this.Controls.Add(txtSearch);

            // DataGridView
            dgvProducts = new DataGridView()
            {
                Location = new Point(20, topBtnY + 100),
                Size = new Size(580, 520),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = ColorTranslator.FromHtml("#F0E6DA"),
                BorderStyle = BorderStyle.FixedSingle
            };
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#4F6815");
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvProducts.DefaultCellStyle.BackColor = Color.White;
            dgvProducts.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#4F6815");
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvProducts.RowTemplate.Height = 30;
            dgvProducts.CellClick += DgvProducts_CellClick;
            this.Controls.Add(dgvProducts);

            // Form on right side
            int startX = 620, startY = 60, lineH = 35;

            Label lblName = new Label() { Text = "ชื่อสินค้า:", Location = new Point(startX, startY), Width = 100 };
            txtName = new TextBox() { Location = new Point(startX + 100, startY - 5), Width = 200 };

            Label lblPrice = new Label() { Text = "ราคา:", Location = new Point(startX, startY + lineH), Width = 100 };
            txtPrice = new TextBox() { Location = new Point(startX + 100, startY + lineH - 5), Width = 200 };

            Label lblQty = new Label() { Text = "จำนวน:", Location = new Point(startX, startY + 2 * lineH), Width = 100 };
            txtQuantity = new TextBox() { Location = new Point(startX + 100, startY + 2 * lineH - 5), Width = 200 };

            Label lblCat = new Label() { Text = "หมวดหมู่:", Location = new Point(startX, startY + 3 * lineH), Width = 100 };
            txtCategory = new TextBox() { Location = new Point(startX + 100, startY + 3 * lineH - 5), Width = 200 };

            Label lblImg = new Label() { Text = "รูปภาพ:", Location = new Point(startX, startY + 4 * lineH), Width = 100 };
            txtImagePath = new TextBox() { Location = new Point(startX + 100, startY + 4 * lineH - 5), Width = 160 };

            btnBrowse = CreateButton("เลือก...", startX + 270, startY + 4 * lineH - 6, 80, 35);
            btnBrowse.Click += BtnBrowse_Click;

            this.Controls.AddRange(new Control[] {
                lblName, txtName, lblPrice, txtPrice, lblQty, txtQuantity,
                lblCat, txtCategory, lblImg, txtImagePath, btnBrowse
            });

            // PictureBox
            picBox = new PictureBox()
            {
                Location = new Point(startX + 60, startY + 5 * lineH + 20),
                Size = new Size(180, 180),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };
            this.Controls.Add(picBox);

            // Buttons for product management - เล็กและเรียงระเบียบ
            int btnY = startY + 5 * lineH + 220;
            int btnWidth = 100;  // ปรับขนาดปุ่มให้เล็กลง (100 px)
            int btnHeight = 30;  // สูง 30 px
            int spacing = 10;

            // ปุ่มจัดการสินค้า
            btnAdd = CreateButton("เพิ่มสินค้า", startX, btnY, btnWidth, btnHeight);
            btnUpdate = CreateButton("แก้ไขสินค้า", startX + btnWidth + spacing, btnY, btnWidth, btnHeight);
            btnDelete = CreateButton("ลบสินค้า", startX + 2 * (btnWidth + spacing), btnY, btnWidth, btnHeight);

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;

            this.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete });

            // ตำแหน่งและขนาด
            int catTextBoxWidth = 150;
            int catTextBoxHeight = 30;
            int catBtnWidth = 80;
            int catBtnHeight = 30;
            int catY = btnY + btnHeight + 15;

            // TextBox สำหรับพิมพ์ชื่อหมวดหมู่
            TextBox txtNewCategory = new TextBox
            {
                Location = new Point(startX, catY),
                Size = new Size(catTextBoxWidth, catTextBoxHeight),
                Font = new Font("Segoe UI", 10F)
            };
            this.Controls.Add(txtNewCategory);

            // ปุ่มเพิ่มหมวดหมู่

            Button btnAddCategory = new Button
            {
                Text = "เพิ่มหมวดหมู่ใหม่",
                Location = new Point(startX + catTextBoxWidth + 10, catY),
                Size = new Size(150, catBtnHeight),
                BackColor = Color.FromArgb(79, 104, 21),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAddCategory.FlatAppearance.BorderSize = 0;
            this.Controls.Add(btnAddCategory);

            btnAddCategory.Click += (s, e) =>
            {
                string newCategory = txtNewCategory.Text.Trim();
                if (string.IsNullOrEmpty(newCategory))
                {
                    MessageBox.Show("กรุณากรอกชื่อหมวดหมู่", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // เพิ่มลง DB
                DatabaseHelper.AddCategory(newCategory);

                // รีเซ็ต TextBox
                txtNewCategory.Text = "";

                // โหลด dropdown ใหม่ใน Form3
                Form3 mainForm = Application.OpenForms.OfType<Form3>().FirstOrDefault();
                if (mainForm != null)
                {
                    mainForm.LoadCategories();
                }

                MessageBox.Show($"เพิ่มหมวดหมู่ '{newCategory}' สำเร็จ ✅");
            };




        }
        private void BtnAddCategory_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox("กรอกชื่อหมวดหมู่ใหม่", "เพิ่มหมวดหมู่", "");
            if (string.IsNullOrWhiteSpace(input)) return;

            // เพิ่มหมวดหมู่ลง DB
            DatabaseHelper.AddCategory(input);

            MessageBox.Show($"เพิ่มหมวดหมู่ '{input}' สำเร็จ ✅");

            // อัปเดต dropdown ใน Form3
            Form3 mainForm = Application.OpenForms.OfType<Form3>().FirstOrDefault();
            if (mainForm != null)
            {
                mainForm.LoadCategories(); // โหลดใหม่
            }

        }




        private Button CreateButton(string text, int x, int y, int width = 100, int height = 35)
        {
            var btn = new Button()
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorTranslator.FromHtml("#4F6815"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(79, 104, 21);
            btn.MouseLeave += (s, e) => btn.BackColor = ColorTranslator.FromHtml("#4F6815");
            return btn;
        }

        private void LoadMenuItems()
        {
            items = DatabaseHelper.GetMenuItems();
            dgvProducts.DataSource = null;

            dgvProducts.Columns.Clear();
            dgvProducts.Columns.Add("Name", "ชื่อสินค้า");
            dgvProducts.Columns.Add("Quantity", "จำนวน");
            dgvProducts.Columns.Add("Price", "ราคา");
            dgvProducts.Columns.Add("Category", "หมวดหมู่");

            foreach (var item in items)
            {
                dgvProducts.Rows.Add(item.Name, item.Quantity, $"{item.Price:F2}", item.Category);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text == "🔍 ค้นหาสินค้า...") return;

            string searchText = txtSearch.Text.Trim().ToLower();
            var filtered = items.FindAll(i => i.Name != null && i.Name.ToLower().Contains(searchText));

            dgvProducts.Rows.Clear();
            foreach (var item in filtered)
            {
                dgvProducts.Rows.Add(item.Name, item.Quantity, $"{item.Price:F2}", item.Category);
            }
        }

        private void DgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvProducts.Rows.Count)
            {
                selectedItem = items[e.RowIndex];
                txtName.Text = selectedItem.Name ?? "";
                txtPrice.Text = selectedItem.Price.ToString("F2");
                txtQuantity.Text = selectedItem.Quantity.ToString();
                txtCategory.Text = selectedItem.Category.ToString();
                txtImagePath.Text = selectedItem.PhotoPath ?? "";

                if (!string.IsNullOrEmpty(selectedItem.PhotoPath) && File.Exists(selectedItem.PhotoPath))
                    picBox.Image = Image.FromFile(selectedItem.PhotoPath);
                else
                    picBox.Image = null;
            }
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.png;*.jpeg";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtImagePath.Text = ofd.FileName;
                    picBox.Image = Image.FromFile(ofd.FileName);
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtPrice.Text, out decimal price) ||
                !int.TryParse(txtQuantity.Text, out int quantity) ||
                !int.TryParse(txtCategory.Text, out int category))
            {
                MessageBox.Show("กรุณากรอกข้อมูลตัวเลขให้ถูกต้อง", "ข้อผิดพลาด");
                return;
            }

            var item = new MenuItem()
            {
                Name = txtName.Text.Trim(),
                Price = price,
                Quantity = quantity,
                Category = category,
                PhotoPath = txtImagePath.Text.Trim()
            };

            DatabaseHelper.AddMenuItem(item);
            MessageBox.Show("เพิ่มสินค้าสำเร็จ ✅");
            LoadMenuItems();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedItem == null)
            {
                MessageBox.Show("กรุณาเลือกสินค้าที่ต้องการแก้ไขก่อน");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) ||
                !int.TryParse(txtQuantity.Text, out int quantity) ||
                !int.TryParse(txtCategory.Text, out int category))
            {
                MessageBox.Show("กรุณากรอกข้อมูลตัวเลขให้ถูกต้อง");
                return;
            }

            selectedItem.Name = txtName.Text;
            selectedItem.Price = price;
            selectedItem.Quantity = quantity;
            selectedItem.Category = category;
            selectedItem.PhotoPath = txtImagePath.Text;

            DatabaseHelper.UpdateMenuItem(selectedItem);
            MessageBox.Show("อัปเดตสินค้าสำเร็จ ✅");
            LoadMenuItems();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedItem == null)
            {
                MessageBox.Show("กรุณาเลือกสินค้าที่ต้องการลบก่อน");
                return;
            }

            if (MessageBox.Show($"ต้องการลบ {selectedItem.Name} ใช่หรือไม่?", "ยืนยัน", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DatabaseHelper.DeleteMenuItem(selectedItem.Id);
                MessageBox.Show("ลบสินค้าสำเร็จ 🗑️");
                LoadMenuItems();
            }
        }


        private void BtnEmployees_Click(object sender, EventArgs e) => new EmployeeCardForm().ShowDialog();
        private void BtnSales_Click(object sender, EventArgs e)
        {
            TopProductsForm topForm = new TopProductsForm();
            topForm.Show(); // ใช้ Show() แทน ShowDialog() เพื่อเปิดแบบไม่บล็อก
        }


        private void BtnOrders_Click(object sender, EventArgs e) => new OrderForm().ShowDialog();

    }
}
