using System;
using System.Drawing;
using System.Windows.Forms;

namespace project
{
    public partial class AdminLoginForm : Form
    {
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;

        public AdminLoginForm()
        {
            InitializeComponent(); // เรียก partial method จาก Designer

            // --- Form Properties ---
            this.Text = "Admin Login";
            this.Size = new Size(400, 250);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.BackColor = Color.White;

            // --- Panel for UI Container ---
            Panel panel = new Panel
            {
                Size = new Size(360, 180),
                Location = new Point(20, 20),
                BackColor = Color.FromArgb(245, 245, 245),
                BorderStyle = BorderStyle.FixedSingle
            };

            // --- Username Label ---
            Label lblUser = new Label
            {
                Text = "Username",
                Location = new Point(30, 30),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true
            };

            // --- Username TextBox ---
            txtUser = new TextBox
            {
                Location = new Point(120, 28),
                Width = 200,
                Font = new Font("Segoe UI", 10)
            };

            // --- Password Label ---
            Label lblPass = new Label
            {
                Text = "Password",
                Location = new Point(30, 70),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true
            };

            // --- Password TextBox ---
            txtPass = new TextBox
            {
                Location = new Point(120, 68),
                Width = 200,
                Font = new Font("Segoe UI", 10),
                PasswordChar = '*'
            };

            // --- Login Button ---
            btnLogin = new Button
            {
                Text = "Login",
                Location = new Point(120, 110),
                Width = 100,
                Height = 35,
                BackColor = Color.Orange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnLogin.FlatAppearance.BorderSize = 0;

            btnLogin.Click += BtnLogin_Click;

            // --- Add controls to panel ---
            panel.Controls.Add(lblUser);
            panel.Controls.Add(txtUser);
            panel.Controls.Add(lblPass);
            panel.Controls.Add(txtPass);
            panel.Controls.Add(btnLogin);

            // --- Add panel to form ---
            this.Controls.Add(panel);

            // --- กด Enter เพื่อ Login ---
            this.AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (AdminSession.Login(txtUser.Text.Trim(), txtPass.Text))
            {
                MessageBox.Show("เข้าสู่ระบบสำเร็จ ✅", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // เปิด AdminForm
                AdminForm adminForm = new AdminForm();
                adminForm.Show();

                // ปิดหน้าจอ Login
                this.Close();
            }
            else
            {
                MessageBox.Show("ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง ❌", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
