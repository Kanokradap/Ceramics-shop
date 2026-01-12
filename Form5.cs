using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace project
{
    public partial class Form5 : Form
    {
        private List<CartItem> cart = new List<CartItem>();

        public Form5()
        {
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeUI()
        {
            // --- Search TextBox ---
            TextBox txtSearch = new TextBox { Location = new Point(10, 10), Width = panelSearch.Width - 20 };
            txtSearch.TextChanged += (s, e) => LoadProducts(txtSearch.Text);
            panelSearch.Controls.Add(txtSearch);

            // --- User Buttons ---
            Button btnLoginLogout = new Button { Text = "Login", Location = new Point(10, 10), Size = new Size(100, 30) };
            btnLoginLogout.Click += BtnLoginLogout_Click;
            panelUser.Controls.Add(btnLoginLogout);

            Button btnUserProfile = new Button { Text = "Profile", Location = new Point(120, 10), Size = new Size(100, 30) };
            btnUserProfile.Click += (s, e) =>
            {
                if (CustomerSession.IsLoggedIn)
                    new UserProfileForm().ShowDialog();
                else
                    MessageBox.Show("Please login first!");
            };
            panelUser.Controls.Add(btnUserProfile);

            Button btnAdmin = new Button { Text = "Admin", Location = new Point(230, 10), Size = new Size(100, 30) };
            btnAdmin.Click += (s, e) => new AdminForm().ShowDialog();
            panelUser.Controls.Add(btnAdmin);

            // --- Category Buttons ---
            string[] categories = { "Plates", "Bowls", "Cups", "Gift Sets" };
            for (int i = 0; i < categories.Length; i++)
            {
                int categoryId = i + 1;
                Button btnCat = new Button
                {
                    Text = categories[i],
                    Location = new Point(10 + i * 100, 10),
                    Size = new Size(90, 30)
                };
                btnCat.Click += (s, e) => LoadProducts("", categoryId);
                panelCategories.Controls.Add(btnCat);
            }

            // --- Checkout Button ---
            Button btnCheckout = new Button { Text = "Checkout", Location = new Point(panelFooter.Width - 120, 20), Size = new Size(100, 40) };
            btnCheckout.Click += BtnCheckout_Click;
            panelFooter.Controls.Add(btnCheckout);

            LoadProducts();
        }

        private void LoadProducts(string searchTerm = "", int categoryFilter = 0)
        {
            panelProducts.Controls.Clear();
            var products = DatabaseHelper.GetMenuItems(); // ดึง MenuItem จริง

            if (categoryFilter > 0)
                products = products.FindAll(p => p.Category == categoryFilter);
            if (!string.IsNullOrEmpty(searchTerm))
                products = products.FindAll(p => p.Name.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0);

            int x = 10, y = 10;
            foreach (var item in products)
            {
                Panel card = new Panel { Location = new Point(x, y), Size = new Size(200, 250), BackColor = Color.White };

                PictureBox pic = new PictureBox { Size = new Size(180, 120), Location = new Point(10, 10), BackColor = Color.LightGray };
                if (item.Photo != null) pic.Image = item.Photo;
                card.Controls.Add(pic);

                Label lblName = new Label { Text = item.Name, Location = new Point(10, 140), AutoSize = true };
                card.Controls.Add(lblName);

                Label lblPrice = new Label { Text = $"฿{item.Price}", Location = new Point(10, 170), AutoSize = true };
                card.Controls.Add(lblPrice);

                Button btnAdd = new Button { Text = "Add to Cart", Location = new Point(10, 200), Size = new Size(180, 30) };
                btnAdd.Click += (s, e) => AddToCart(item);
                card.Controls.Add(btnAdd);

                panelProducts.Controls.Add(card);
                x += 220;
                if (x + 200 > panelProducts.Width) { x = 10; y += 270; }
            }
        }

        private void AddToCart(MenuItem item)
        {
            var exist = cart.Find(c => c.Product.Id == item.Id);
            if (exist != null) exist.Quantity++;
            else cart.Add(new CartItem { Product = item, Quantity = 1 });

            RenderCart();
        }

        private void RenderCart()
        {
            panelCartItems.Controls.Clear();
            int y = 10;
            decimal total = 0;
            foreach (var item in cart)
            {
                Label lbl = new Label
                {
                    Text = $"{item.Product.Name} x{item.Quantity} = ฿{item.Product.Price * item.Quantity}",
                    Location = new Point(10, y),
                    AutoSize = true
                };
                panelCartItems.Controls.Add(lbl);
                y += 25;
                total += item.Product.Price * item.Quantity;
            }

            Label lblTotal = new Label { Text = $"Total: ฿{total}", Location = new Point(10, y + 10), AutoSize = true };
            panelCartItems.Controls.Add(lblTotal);
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Cart is empty!");
                return;
            }

            MessageBox.Show("Proceed to checkout...");
            cart.Clear();
            RenderCart();
        }
        private void panelCategories_Paint(object sender, PaintEventArgs e) { }
        private void panelSearch_Paint(object sender, PaintEventArgs e) { }
        private void panelCartItems_Paint(object sender, PaintEventArgs e) { }
        private void panelUser_Paint(object sender, PaintEventArgs e) { }
        private void panelFooter_Paint(object sender, PaintEventArgs e) { }
        private void panelAbout_Paint(object sender, PaintEventArgs e) { }
        private void panelProducts_Paint(object sender, PaintEventArgs e)
        {
            // ไม่ต้องทำอะไร
        }



        private void BtnLoginLogout_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn.Text == "Login")
            {
                btn.Text = "Logout";
                MessageBox.Show("Logged in!");
            }
            else
            {
                btn.Text = "Login";
                cart.Clear();
                RenderCart();
                MessageBox.Show("Logged out!");
            }
        }
    }
}
