using System;
using System.Drawing;
using System.Windows.Forms;

namespace project
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Form with Image";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // สร้าง PictureBox ให้เต็มจอ
            PictureBox picture = new PictureBox
            {
                Dock = DockStyle.Fill, // ทำให้เต็ม Form
                SizeMode = PictureBoxSizeMode.StretchImage, // ยืดรูปเต็ม PictureBox
                Image = Image.FromFile(@"D:\C#\Contact Us.png")
            };

            // เพิ่ม PictureBox ลงใน Form
            this.Controls.Add(picture);


            // สร้างปุ่มย้อนกลับ
            // สร้างปุ่มย้อนกลับ
            //Button backButton = new Button
            {
                //Text = "Back",
                //Location = new Point(10, 10), // มุมบนซ้าย
                //Size = new Size(100, 35),
                //BackColor = Color.Gray,
                //ForeColor = Color.White,
                //FlatStyle = FlatStyle.Flat
            };
            //backButton.FlatAppearance.BorderSize = 0;

            // กดแล้วเปิด Form3
            //ackButton.Click += (s, e) =>
            {
                //Form3 form3 = new Form3();
                //form3.Show();
                //t//his.Close();
            };

            // เพิ่มปุ่มลงใน Form
            //this.Controls.Add(backButton);
            //backButton.BringToFront(); // ทำให้ปุ่มอยู่บน PictureBox

        }
    }
}
