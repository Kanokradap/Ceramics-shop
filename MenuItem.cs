using System.Drawing;
using System.IO;

namespace project
{
    public class MenuItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int Category { get; set; }

        public string PhotoPath { get; set; }

        // Photo จะโหลดรูปจาก PhotoPath อัตโนมัติ
        public Image Photo
        {
            get
            {
                if (!string.IsNullOrEmpty(PhotoPath) && File.Exists(PhotoPath))
                {
                    try
                    {
                        using (var temp = new Bitmap(PhotoPath))
                        {
                            return new Bitmap(temp);
                        }
                    }
                    catch
                    {
                        return null; // ถ้าโหลดไม่ได้
                    }
                }
                return null;
            }
        }
    }
}
