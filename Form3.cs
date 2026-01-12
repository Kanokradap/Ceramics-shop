using project;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace project
{
    public class Form3 : Form
    {
        private List<CartItem> cart = new List<CartItem>();
        private TextBox txtSearch;
        private Button btnUserProfile;
        private Button btnLoginLogout;
        private Button btnViewCart;
        private Button btnAboutUs;


        private Panel topBar;
        private Panel categoryPanel;
       

        private Panel panelProducts;

        private Panel cartPanel;
        private Panel cartItemsPanel;
        private Label labelCartTotal;
        private ComboBox cbCategoryDropdown;


        public Form3()
        {
            this.Text = "Ceramics Studio";
            this.Size = new Size(1350, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(242, 216, 143);
            this.AutoScroll = true;

            InitializeControls();
            LoadProducts(0, ""); // แสดงสินค้าทั้งหมดตอนเปิด
            InitializeCartPanel();
            UpdateLoginLogoutButton();
        }
        private int GetSelectedCategory()
        {
            // ตรวจสอบ dropdown ก่อน
            if (cbCategoryDropdown.SelectedItem is CategoryItem selected)
                return selected.Id;

            // ถ้าไม่มีอะไรเลือก คืนค่า 0 (All Products)
            return 0;
        }


        private void InitializeControls()
        {
            // Top bar
            topBar = new Panel
            {
                Size = new Size(this.ClientSize.Width, 80),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(227, 104, 136),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(topBar);

            // สร้างปุ่มครั้งเดียว
            btnLoginLogout = CreateTopButton("Login", BtnLoginLogout_Click, Color.FromArgb(180, 181, 52));
            btnAdmin = CreateTopButton("Admin", BtnAdmin_Click, Color.FromArgb(180, 181, 52));
            btnUserProfile = CreateTopButton("User", (s, e) => new UserProfileForm().ShowDialog(), Color.FromArgb(180, 181, 52));
            btnViewCart = CreateTopButton("View Cart", BtnViewCart_Click, Color.FromArgb(180, 181, 52));
            btnAboutUs = CreateTopButton("About Us", BtnAboutUs_Click, Color.FromArgb(180, 181, 52));
            topBar.Controls.Add(btnAboutUs);

            topBar.Controls.AddRange(new Control[] { btnViewCart, btnUserProfile, btnAdmin, btnLoginLogout });
            LayoutTopBar();

            // ซ่อน/โชว์ตามสถานะ login
            UpdateLoginLogoutButton();

            Label lblShopName = new Label
            {
                Text = "Ceramics Studio By CHOUCHOU",                       
                Font = new Font("Century Gothic", 17F, FontStyle.Bold), 
                ForeColor = Color.WhiteSmoke,                        
                AutoSize = true,
                Location = new Point(20, (topBar.Height - 30) / 2), // 20px จากซ้าย กึ่งกลางแนวตั้ง
                Anchor = AnchorStyles.Left | AnchorStyles.Top
            };

            topBar.Controls.Add(lblShopName);

            // FlowLayoutPanel สำหรับ dropdown + search
            FlowLayoutPanel topFlow = new FlowLayoutPanel
            {
                Location = new Point(10, 10),
                Size = new Size(topBar.Width - 20, 60),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            topBar.Controls.Add(topFlow);



            // สร้าง ComboBox
            cbCategoryDropdown = new ComboBox
            {
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11F),
                Margin = new Padding(400, 15, 5, 10)
            };

            // โหลดหมวดหมู่จากฐานข้อมูล
            LoadCategories();

            // Event เมื่อเลือกหมวด
            cbCategoryDropdown.SelectedIndexChanged += (s, e) =>
            {
                int catId = GetSelectedCategory();
                LoadProducts(catId, txtSearch.Text.Trim());
            };

            topFlow.Controls.Add(cbCategoryDropdown);


            // Search box
            txtSearch = new TextBox
            {
                Width = 250,
                Height = 32,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Gray,
                Text = "Search products...",
                Margin = new Padding(10, 15, 5, 10)
            };
            txtSearch.GotFocus += (s, e) => { if (txtSearch.Text == "Search products...") { txtSearch.Text = ""; txtSearch.ForeColor = Color.Black; } };
            txtSearch.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(txtSearch.Text)) { txtSearch.Text = "Search products..."; txtSearch.ForeColor = Color.Gray; } };
            txtSearch.TextChanged += (s, e) =>
            {
                int selectedCategory = GetSelectedCategory();
                LoadProducts(selectedCategory, txtSearch.Text.Trim());
            };
            topFlow.Controls.Add(txtSearch);

            // Products Panel
            panelProducts = new Panel
            {
                Location = new Point(20, topBar.Bottom + 10),
                Size = new Size(this.ClientSize.Width - 460, this.ClientSize.Height - topBar.Bottom - 40),
                AutoScroll = true,
                BackColor = Color.FromArgb(242, 216, 143),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            this.Controls.Add(panelProducts);
        
            


        }
        public void UpdateCategoryDropdown(List<CategoryItem> newCategories)
        {
            cbCategoryDropdown.Items.Clear();
            cbCategoryDropdown.Items.Add(new CategoryItem(0, "All Products"));

            foreach (var cat in newCategories)
            {
                cbCategoryDropdown.Items.Add(cat);
            }

            cbCategoryDropdown.SelectedIndex = 0;
        }


        private Button CreateTopButton(string text, EventHandler click, Color backColor)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(120, 35),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += click;
            return btn;
        }

        private void LayoutTopBar()
        {
            int spacing = 10;
            int rightMargin = 20;
            int currentX = topBar.ClientSize.Width - rightMargin;

            PlaceTopButton(btnLoginLogout, ref currentX, spacing);
            PlaceTopButton(btnAdmin, ref currentX, spacing);
            PlaceTopButton(btnUserProfile, ref currentX, spacing);
            PlaceTopButton(btnViewCart, ref currentX, spacing);
            PlaceTopButton(btnAboutUs, ref currentX, spacing);
            btnUserProfile.Left += 150; // เลื่อนปุ่มไปทางขวา 20 พิกเซล
            btnAboutUs.Left += 300;
            btnViewCart.Left += 60;
            btnAdmin.Left += 30;
            btnLoginLogout.Left += 10;
        }



        private void PlaceTopButton(Button btn, ref int currentX, int spacing)
        {
            if (btn == null) return;
            currentX -= btn.Width;
            btn.Location = new Point(currentX, (topBar.Height - btn.Height) / 2);
            currentX -= spacing;
        }

        private void InitializeCartPanel()
        {
            cartPanel = new Panel
            {
                Size = new Size(380, this.ClientSize.Height - 100),
                BackColor = Color.FromArgb(227, 104, 136),
                Location = new Point(this.ClientSize.Width - 400, 100),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom
            };
            this.Controls.Add(cartPanel);

            // Header
            Panel header = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(cartPanel.Width, 30),
                BackColor = Color.FromArgb(180, 181, 52)
            };
            header.Controls.Add(new Label
            {
                Text = "Your Cart",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 5)
            });
            cartPanel.Controls.Add(header);

            // Items Panel
            cartItemsPanel = new Panel
            {
                Location = new Point(0, header.Bottom),
                Size = new Size(cartPanel.Width, cartPanel.Height - 150), // ขยายให้พอวาง label VAT
                AutoScroll = true,
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            cartPanel.Controls.Add(cartItemsPanel);

            // VAT & Total
            labelCartTotal = new Label
            {
                Location = new Point(10, cartPanel.Height - 110),
                Size = new Size(cartPanel.Width - 20, 60),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            cartPanel.Controls.Add(labelCartTotal);

            // Checkout
            Button btnCheckoutCart = new Button
            {
                Text = "Checkout",
                Size = new Size(cartPanel.Width - 20, 40),
                Location = new Point(10, cartPanel.Height - 50),
                BackColor = Color.FromArgb(102, 152, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            btnCheckoutCart.FlatAppearance.BorderSize = 0;
            btnCheckoutCart.Click += (s, e) => Checkout_Click(null, null);
            cartPanel.Controls.Add(btnCheckoutCart);

            this.Resize += (s, e) =>
            {
                cartPanel.Location = new Point(this.ClientSize.Width - cartPanel.Width - 10, cartPanel.Location.Y);
                cartItemsPanel.Size = new Size(cartPanel.Width, cartPanel.Height - 150);
                labelCartTotal.Location = new Point(10, cartPanel.Height - 110);
            };
        }


        // -------------------------
        // LOAD PRODUCTS, CART, LOGIN
        // -------------------------
        private bool IsSearchPlaceholder()
        {
            return txtSearch == null || txtSearch.Text == "Search products...";
        }

        private void LoadProducts(int categoryFilter, string searchTerm = "")
        {
            panelProducts.Controls.Clear();
            var products = DatabaseHelper.GetMenuItems() ?? new List<MenuItem>();

            // กรองตามหมวดหมู่
            if (categoryFilter > 0)
                products = products.FindAll(p => p.Category == categoryFilter);

            // กรองตามค้นหา ถ้าไม่ใช่ placeholder
            if (!string.IsNullOrEmpty(searchTerm) && !IsSearchPlaceholder())
                products = products.FindAll(p => p.Name.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0);

            // --- สร้างการ์ดสินค้าเหมือนเดิม ---
            int hSpacing = 20, vSpacing = 20, cardHeight = 320, initY = 10, minCardWidth = 220;
            int cardsPerRow = Math.Max(1, (panelProducts.ClientSize.Width - hSpacing) / (minCardWidth + hSpacing));
            int cardWidth = (panelProducts.ClientSize.Width - (cardsPerRow + 1) * hSpacing) / cardsPerRow;
            int initX = hSpacing;

            int col = 0, row = 0;
            foreach (var item in products)
            {
                int posX = initX + col * (cardWidth + hSpacing);
                int posY = initY + row * (cardHeight + vSpacing);

                Panel card = new Panel
                {
                    Width = cardWidth,
                    Height = cardHeight,
                    Location = new Point(posX, posY),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                PictureBox picBox = new PictureBox
                {
                    Size = new Size(cardWidth - 20, 150),
                    Location = new Point(10, 10),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.FromArgb(242, 216, 143),
                    Image = item.Photo
                };
                if (item.Photo == null)
                    picBox.Paint += (s, ev) => ev.Graphics.DrawString("No Image", this.Font, Brushes.Gray, new PointF(85, 40));

                Label nameLabel = new Label { Text = item.Name, Font = new Font("Segoe UI Semibold", 12F), ForeColor = Color.FromArgb(102, 0, 51), AutoSize = true, Location = new Point(10, 170) };
                Label priceLabel = new Label { Text = $"฿{item.Price:N2}", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(255, 51, 153), AutoSize = true, Location = new Point(10, cardHeight - 75) };

                NumericUpDown quantityInput = new NumericUpDown { Minimum = 1, Maximum = item.Quantity > 0 ? item.Quantity : 1, Value = 1, Width = 50, Enabled = item.Quantity > 0, Font = new Font("Segoe UI", 9F), Location = new Point(10, cardHeight - 35) };

                Button addButton = new Button
                {
                    Text = item.Quantity > 0 ? "Add to Cart" : "Out of Stock",
                    Enabled = item.Quantity > 0,
                    BackColor = item.Quantity > 0 ? Color.FromArgb(240, 140, 33) : Color.Gray,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(140, 30),
                    Location = new Point(cardWidth - 150, cardHeight - 35)
                };
                addButton.FlatAppearance.BorderSize = 0;
                addButton.Click += (s, ev) => AddToCartClick(item, quantityInput, addButton);

                card.Controls.AddRange(new Control[] { picBox, nameLabel, priceLabel, quantityInput, addButton });
                panelProducts.Controls.Add(card);

                col++;
                if (col == cardsPerRow) { col = 0; row++; }
            }
        }


        private void AddToCartClick(MenuItem item, NumericUpDown quantityInput, Button addButton)
        {
            if (!CustomerSession.IsLoggedIn)
            {
                MessageBox.Show("Please log in to place an order", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                using (Form1 loginForm = new Form1()) { loginForm.ShowDialog(); }
                UpdateLoginLogoutButton();
                return;
            }

            int qty = (int)quantityInput.Value;
            if (qty > item.Quantity) { MessageBox.Show("Not enough stock!"); return; }

            item.Quantity -= qty;

            var exist = cart.Find(c => c.Product.Id == item.Id);
            if (exist != null) exist.Quantity += qty;
            else cart.Add(new CartItem { Product = item, Quantity = qty });

            MessageBox.Show("Item added to cart!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (item.Quantity <= 0)
            {
                addButton.Text = "Out of Stock";
                addButton.Enabled = false;
                quantityInput.Enabled = false;
            }

            RenderCart();
        }

        private void BtnViewCart_Click(object sender, EventArgs e)
        {
            cartPanel.Visible = !cartPanel.Visible;
            RenderCart();
        }

        private void RenderCart()
        {
            cartItemsPanel.Controls.Clear();
            int y = 0;
            decimal total = 0;

            foreach (var item in cart.ToList())
            {
                Panel card = new Panel
                {
                    Location = new Point(0, y),
                    Size = new Size(cartItemsPanel.Width - 20, 80),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                PictureBox pic = new PictureBox
                {
                    Location = new Point(5, 5),
                    Size = new Size(70, 70),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = item.Product.Photo,
                    BackColor = Color.FromArgb(242, 216, 143) // Butter
                };

                Label lblName = new Label { Text = item.Product.Name, Location = new Point(85, 10), Font = new Font("Segoe UI", 10F, FontStyle.Bold), AutoSize = true };
                Label lblQty = new Label { Text = $"Qty: {item.Quantity}", Location = new Point(85, 40), AutoSize = true };
                Label lblPrice = new Label { Text = $"฿{item.Product.Price * item.Quantity:N2}", Location = new Point(card.Width - 100, 30), AutoSize = true, ForeColor = Color.FromArgb(255, 51, 153) };

                Button btnRemove = new Button { Text = "X", Location = new Point(card.Width - 40, 20), Size = new Size(30, 30), BackColor = Color.FromArgb(240, 140, 33), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnRemove.FlatAppearance.BorderSize = 0;
                btnRemove.Click += (s, e) =>
                {
                    item.Product.Quantity += item.Quantity;
                    cart.Remove(item);
                    int selCat = GetSelectedCategory();
                    LoadProducts(selCat, txtSearch.Text.Trim());
                    RenderCart();
                };

                card.Controls.AddRange(new Control[] { pic, lblName, lblQty, lblPrice, btnRemove });
                cartItemsPanel.Controls.Add(card);

                y += 90;
                total += item.Product.Price * item.Quantity;
            }

            decimal vat = total * 0.07m;
            decimal totalWithVat = total + vat;

            labelCartTotal.Text = $"Total: ฿{total:N2} + VAT 7% = ฿{vat:N2}\nGrand Total: ฿{totalWithVat:N2}";
        }

        private void BtnLoginLogout_Click(object sender, EventArgs e)
        {
            if (!CustomerSession.IsLoggedIn)
            {
                using (Form1 loginForm = new Form1())
                {
                    loginForm.ShowDialog();
                }
            }
            else
            {
                CustomerSession.Logout();
                cart.Clear();
                LoadProducts(0, txtSearch.Text.Trim());
            }

            // อัปเดตปุ่ม
            UpdateLoginLogoutButton();
        }


        private void UpdateLoginLogoutButton()
        {
            btnLoginLogout.Text = CustomerSession.IsLoggedIn ? "Logout" : "Login";

            // ซ่อน User ปุ่มถ้ายังไม่ login
            btnUserProfile.Visible = CustomerSession.IsLoggedIn;

            // Admin จะซ่อนเมื่อ login
            btnAdmin.Visible = !CustomerSession.IsLoggedIn;
        }



        private void Checkout_Click(object sender, EventArgs e)
        {
            if (!CustomerSession.IsLoggedIn)
            {
                MessageBox.Show("You must login first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cart.Count == 0)
            {
                MessageBox.Show("Cart is empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var checkoutForm = new CheckoutForm(cart))
            {
                if (checkoutForm.ShowDialog() == DialogResult.OK)
                {
                    cart.Clear();
                    int selCat = GetSelectedCategory();
                    LoadProducts(selCat, txtSearch.Text.Trim());
                    RenderCart();
                    MessageBox.Show("Purchase completed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private Button btnAdmin;

        public void LoadCategories()
        {
            int selectedCatId = cbCategoryDropdown.SelectedItem is CategoryItem selectedItem ? selectedItem.Id : 0;
            cbCategoryDropdown.Items.Clear();

            // ดึงทุกหมวดจาก categories
            DataTable dt = DatabaseHelper.GetCategories();

            cbCategoryDropdown.Items.Add(new CategoryItem(0, "All Products")); // หมวดแรก

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["id"]);
                string name = row["name"].ToString();
                cbCategoryDropdown.Items.Add(new CategoryItem(id, name));
            }

            cbCategoryDropdown.DropDownHeight = 150;
            cbCategoryDropdown.IntegralHeight = false;

            foreach (var item in cbCategoryDropdown.Items)
            {
                if (item is CategoryItem cat && cat.Id == selectedCatId)
                {
                    cbCategoryDropdown.SelectedItem = item;
                    return;
                }
            }

            if (cbCategoryDropdown.Items.Count > 0)
                cbCategoryDropdown.SelectedIndex = 0;
        }



        private void BtnAboutUs_Click(object sender, EventArgs e)
        {
            Form4 aboutForm = new Form4();
            aboutForm.ShowDialog(); // เปิดแบบ Dialog
        }
        private AdminLoginForm adminForm; // เก็บ instance

        private void BtnAdmin_Click(object sender, EventArgs e)
        {
            if (adminForm == null || adminForm.IsDisposed)
            {
                adminForm = new AdminLoginForm();
                adminForm.Show();           // เปิดแบบ non-modal
                adminForm.BringToFront();   // ให้ขึ้นด้านหน้า
            }
            else
            {
                adminForm.BringToFront();   // ถ้าเปิดอยู่แล้ว ให้อยู่ด้านหน้า
                adminForm.Focus();          // ให้ฟอร์ม active
            }
        }




        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1378, 867);
            this.Name = "Form3";
            this.ResumeLayout(false);
        }
    }
}
