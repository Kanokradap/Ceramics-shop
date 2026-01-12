using System;
using System.Collections.Generic;

namespace project
{
    public class Order
    {
        public int Id { get; set; }                    // รหัสคำสั่งซื้อ (Primary Key)
        public int CustomerId { get; set; }            // รหัสลูกค้า (เชื่อมกับ CustomerSession)
        public string CustomerName { get; set; }       // ชื่อลูกค้า
        public string DeliveryAddress { get; set; }    // ที่อยู่จัดส่ง
        public decimal TotalAmount { get; set; }       // ราคารวมทั้งหมด (รวม VAT + ค่าจัดส่ง)
        public string Status { get; set; } = "Pending"; // สถานะคำสั่งซื้อเริ่มต้น
        public string SlipPath { get; set; }           // พาธของสลิปการชำระเงิน
        public string ProfileImagePath { get; set; }   // (ถ้ามี) รูปโปรไฟล์ลูกค้า
        public DateTime CreatedAt { get; set; } = DateTime.Now; // วันที่สร้างออเดอร์
        public List<OrderItem> Items { get; set; } = new List<OrderItem>(); // รายการสินค้าในออเดอร์
    }
}
