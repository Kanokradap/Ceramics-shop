using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using project;

namespace project
{
    public partial class CartForm : Form
    {
        private List<CartItem> cart;
        private DataGridView dgvCart;
        private Button btnRemoveSelected;
        private Button btnCheckout;
        private Label lblTotal;

        private decimal shippingFee = 100m; // ค่าจัดส่งคงที่
        private decimal vatRate = 0.07m;    // VAT 7%

        public CartForm(List<CartItem> cartItems)
        {
            cart = cartItems;
            InitializeComponent();
            InitializeCartForm();
            UpdateCart();
        }

        private void InitializeCartForm()
        {
            this.Text = "ตะกร้าสินค้า";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 245, 245);

            dgvCart = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(540, 300),
                ReadOnly = false,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                RowHeadersWidth = 50
            };

            dgvCart.Columns.Add("Quantity", "จำนวน");
            dgvCart.Columns.Add("ProductName", "สินค้า");
            dgvCart.Columns.Add("Subtotal", "ราคารวม (฿)");
            dgvCart.EditingControlShowing -= DgvCart_EditingControlShowing;
            dgvCart.EditingControlShowing += DgvCart_EditingControlShowing;
            dgvCart.CellEndEdit -= DgvCart_CellEndEdit;
            dgvCart.CellEndEdit += DgvCart_CellEndEdit;

            btnRemoveSelected = new Button
            {
                Text = "ลบสินค้าที่เลือก",
                Location = new Point(20, 330),
                Size = new Size(540, 30),
                BackColor = Color.FromArgb(220, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRemoveSelected.FlatAppearance.BorderSize = 0;
            btnRemoveSelected.Click -= BtnRemoveSelected_Click;
            btnRemoveSelected.Click += BtnRemoveSelected_Click;

            lblTotal = new Label
            {
                Text = "ยอดรวม: ฿0.00",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(20, 370),
                AutoSize = true
            };

            btnCheckout = new Button
            {
                Text = "ชำระเงิน",
                Size = new Size(540, 40),
                Location = new Point(20, 400),
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.Click -= BtnCheckout_Click;
            btnCheckout.Click += BtnCheckout_Click;

            this.Controls.AddRange(new Control[] { dgvCart, btnRemoveSelected, lblTotal, btnCheckout });
        }

        private void UpdateCart()
        {
            dgvCart.Rows.Clear();
            decimal subtotal = 0m;

            foreach (var item in cart)
            {
                decimal itemTotal = item.Product.Price * item.Quantity;
                dgvCart.Rows.Add(item.Quantity, item.Product.Name, itemTotal.ToString("N2"));
                subtotal += itemTotal;
            }

            decimal vat = subtotal * vatRate;
            decimal totalWithVAT = subtotal + vat;
            decimal grandTotal = totalWithVAT + shippingFee;

            lblTotal.Text = $"ราคาสินค้ารวม: ฿{subtotal:N2}\n" +
                            $"VAT 7%: ฿{vat:N2}\n" +
                            $"รวมทั้งหมด: ฿{totalWithVAT:N2}\n" +
                            $"ค่าจัดส่ง: ฿{shippingFee:N2}\n" +
                            $"ยอดสุทธิ: ฿{grandTotal:N2}";
        }

        private void BtnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count > 0)
            {
                int index = dgvCart.SelectedRows[0].Index;
                cart.RemoveAt(index);
                UpdateCart();
            }
        }

        private void DgvCart_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvCart.CurrentCell.ColumnIndex == 0)
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress -= Tb_KeyPress;
                    tb.KeyPress += Tb_KeyPress;
                }
            }
        }

        private void DgvCart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                int row = e.RowIndex;
                int newQty;
                if (int.TryParse(dgvCart.Rows[row].Cells[0].Value.ToString(), out newQty))
                {
                    var item = cart[row];
                    if (newQty <= 0) dgvCart.Rows[row].Cells[0].Value = item.Quantity;
                    else
                    {
                        int delta = newQty - item.Quantity;
                        item.Quantity = newQty;
                        item.Product.Quantity -= delta;
                        UpdateCart();
                    }
                }
                else
                {
                    dgvCart.Rows[row].Cells[0].Value = cart[row].Quantity;
                }
            }
        }

        private void Tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("ตะกร้าว่าง", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- สร้าง CheckoutForm แบบใหม่ ---
            using (var checkoutForm = new CheckoutForm(cart))
            {
                if (checkoutForm.ShowDialog() == DialogResult.OK)
                {
                    cart.Clear();
                    UpdateCart();
                    MessageBox.Show("สั่งซื้อเรียบร้อยแล้ว!", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }

    }
}

