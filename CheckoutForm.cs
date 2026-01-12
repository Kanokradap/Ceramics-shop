using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace project
{
    public partial class CheckoutForm : Form
    {
        private readonly List<CartItem> CartItems;
        private readonly decimal shippingFee = 100m;
        private bool isSubmitting = false;

        // UI Components
        private TextBox txtName;
        private TextBox txtAddress;
        private PictureBox slipPreview;
        private PictureBox qrPreview;
        private Button btnUploadSlip;
        private Button btnConfirm;
        private Button btnCancel;
        private Label lblTotalAmount;
        private string slipPath;
        private string qrPath = @"D:\C#\Qr.jpg";

        public string SlipPath => slipPath;
        public string QRPath => qrPath;
        public string CustomerName => txtName.Text.Trim();
        public string DeliveryAddress => txtAddress.Text.Trim();
        public decimal TotalAmount { get; private set; }

        public CheckoutForm(List<CartItem> cart)
        {
            CartItems = cart;
            InitializeForm();
            PopulateOrderSummary();
        }

        private void InitializeForm()
        {
            this.Text = "Checkout";
            this.Size = new Size(500, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(15),
                BackColor = Color.White
            };
            this.Controls.Add(mainPanel);

            Font titleFont = new Font("Segoe UI Semibold", 16, FontStyle.Bold);
            Font labelFont = new Font("Segoe UI", 10);
            Font boldFont = new Font("Segoe UI", 11, FontStyle.Bold);

            Color pinkMain = Color.FromArgb(255, 105, 180);
            Color pinkSoft = Color.FromArgb(255, 182, 193);

            // ---------- Header ----------
            var lblHeader = new Label
            {
                Text = "Checkout",
                Font = titleFont,
                ForeColor = pinkMain,
                AutoSize = true,
                Location = new Point(180, 10)
            };
            mainPanel.Controls.Add(lblHeader);

            int y = 60;

            // ---------- Customer Info ----------
            mainPanel.Controls.Add(new Label { Text = "Customer Info", Font = boldFont, ForeColor = pinkMain, Location = new Point(15, y) });
            y += 30;

            int labelWidth = 70; // กำหนดความกว้างของ Label
            int textboxX = 15 + labelWidth + 5;  // ใช้ textboxX แทน hardcode

            // ---------- Name ----------
            var lblName = new Label
            {
                Text = "Name:",
                Font = labelFont,
                Location = new Point(15, y + 5),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };
            mainPanel.Controls.Add(lblName);

            txtName = new TextBox
            {
                Font = labelFont,
                Location = new Point(textboxX, y),
                Width = 300,
                Height = 25,
                Multiline = false,
                Padding = new Padding(5, 0, 0, 0),
                TextAlign = HorizontalAlignment.Left
            };
            mainPanel.Controls.Add(txtName);
            y += 40;

            // ---------- Address ----------
            var lblAddress = new Label
            {
                Text = "Address:",
                Font = labelFont,
                Location = new Point(15, y + 5),
                Width = labelWidth,
                TextAlign = ContentAlignment.MiddleRight
            };
            mainPanel.Controls.Add(lblAddress);

            txtAddress = new TextBox
            {
                Font = labelFont,
                Location = new Point(textboxX, y),
                Width = 300,
                Height = 50,
                Multiline = true,
                Padding = new Padding(5, 3, 0, 3),
                TextAlign = HorizontalAlignment.Left
            };
            mainPanel.Controls.Add(txtAddress);
            y += 65;


            // ---------- Order Summary ----------
            mainPanel.Controls.Add(new Label { Text = "Order Summary", Font = boldFont, ForeColor = pinkMain, Location = new Point(15, y) });
            y += 30;

            var orderPanel = new Panel
            {
                Location = new Point(15, y),
                Size = new Size(430, 130),
                BackColor = Color.FromArgb(255, 240, 245),
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true
            };
            mainPanel.Controls.Add(orderPanel);

            var dgvOrder = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                DataSource = CartItems.Select(i => new
                {
                    i.Product.Name,
                    Quantity = i.Quantity,
                    Price = $"{i.Product.Price:N2} ฿",
                    Total = $"{(i.Product.Price * i.Quantity):N2} ฿"
                }).ToList()
            };
            orderPanel.Controls.Add(dgvOrder);
            y += 140;

            // ---------- Total ----------
            lblTotalAmount = new Label
            {
                Font = boldFont,
                ForeColor = Color.FromArgb(26, 26, 26),
                Location = new Point(15, y),
                AutoSize = true
            };
            mainPanel.Controls.Add(lblTotalAmount);
            y += 40;

            // ---------- QR Payment ----------
            mainPanel.Controls.Add(new Label { Text = "Scan to Pay", Font = boldFont, ForeColor = pinkMain, Location = new Point(15, y) });
            y += 30;

            qrPreview = new PictureBox
            {
                Size = new Size(170, 170),
                Location = new Point(150, y),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            if (File.Exists(qrPath))
                qrPreview.Image = Image.FromFile(qrPath);

            mainPanel.Controls.Add(qrPreview);
            y += 180;

            // ---------- Upload Slip ----------
            mainPanel.Controls.Add(new Label { Text = "Upload Payment Slip", Font = boldFont, ForeColor = pinkMain, Location = new Point(15, y) });
            y += 30;

            slipPreview = new PictureBox
            {
                Size = new Size(170, 120),
                Location = new Point(150, y),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            mainPanel.Controls.Add(slipPreview);

            btnUploadSlip = new Button
            {
                Text = "Choose File",
                Location = new Point(330, y + 40),
                Size = new Size(100, 30),
                BackColor = pinkMain,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnUploadSlip.FlatAppearance.BorderSize = 0;
            btnUploadSlip.Click += BtnUploadSlip_Click;
            mainPanel.Controls.Add(btnUploadSlip);
            y += 130;

            // ---------- Confirm / Cancel ----------
            btnConfirm = new Button
            {
                Text = "Confirm",
                Location = new Point(100, y),
                Size = new Size(120, 35),
                BackColor = pinkMain,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = true
            };
            btnConfirm.Click += BtnConfirm_Click;
            mainPanel.Controls.Add(btnConfirm);

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(250, y),
                Size = new Size(120, 35),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            mainPanel.Controls.Add(btnCancel);

            ApplyHoverEffect(btnUploadSlip, pinkMain, pinkSoft);
            ApplyHoverEffect(btnConfirm, pinkMain, pinkSoft);
            ApplyHoverEffect(btnCancel, Color.Gray, Color.DimGray);
        }

        private void PopulateOrderSummary()
        {
            decimal subtotal = CartItems.Sum(i => i.Product.Price * i.Quantity);
            decimal vat = subtotal * 0.07m;
            TotalAmount = subtotal + vat + shippingFee;

            lblTotalAmount.Text =
                $"Total: {TotalAmount:N2} ฿ (VAT 7% + Shipping {shippingFee:N0} ฿)";
        }

        private void BtnUploadSlip_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Upload Payment Slip";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string folder = Path.Combine(Application.StartupPath, "Slips");
                    Directory.CreateDirectory(folder);

                    string fileName = $"Slip_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                    string dest = Path.Combine(folder, fileName);

                    File.Copy(ofd.FileName, dest, true);
                    slipPath = dest;
                    slipPreview.Image = Image.FromFile(dest);

                    // หลังจากอัพโหลดสลิป ให้ปุ่ม Confirm ใช้งานได้
                    btnConfirm.Enabled = true;
                }
            }
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (isSubmitting) return;

            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Please fill name and address.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(slipPath))
            {
                MessageBox.Show("Please upload payment slip.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                isSubmitting = true;
                btnConfirm.Enabled = false;

                if (DatabaseHelper.OrderAlreadyExists(CustomerSession.CustomerId, CartItems, TotalAmount))
                {
                    MessageBox.Show("This payment slip has already been submitted!", "Duplicate Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    isSubmitting = false;
                    btnConfirm.Enabled = true;
                    return;
                }

                int orderId = DatabaseHelper.InsertOrderWithItems(
                    CustomerSession.CustomerId,
                    CustomerName,
                    DeliveryAddress,
                    TotalAmount,
                    slipPath,
                    CartItems
                );

                // --- สร้าง PDF ใบเสร็จ ---
                string receiptPath = Path.Combine(Application.StartupPath, $"Receipt_{DateTime.Now:yyyyMMddHHmmss}.pdf");
                PDFHelper.CreateReceipt(
    receiptPath,       // filePath
    CartItems,         // List<CartItem>
    TotalAmount,       // totalWithVAT
    CustomerName,      // customerName
    DeliveryAddress,   // customerAddress
    "9632587410",      // taxId
    slipPath,          // slipPath
    qrPath             // qrPath
);


                MessageBox.Show("Order placed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // --- เปิด PDF ใบเสร็จอัตโนมัติ ---
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = receiptPath,
                    UseShellExecute = true
                });

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR: " + ex.Message);
                isSubmitting = false;
                btnConfirm.Enabled = true;
            }
        }


        private void ApplyHoverEffect(Button btn, Color normal, Color hover)
        {
            btn.BackColor = normal;
            btn.MouseEnter += (s, e) => btn.BackColor = hover;
            btn.MouseLeave += (s, e) => btn.BackColor = normal;
        }
    }
}
