using System;
using System.Collections.Generic;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace project
{
    public static class PDFHelper
    {
        private static readonly string ShopName = "Ceramics Studio by CHOUCHOU";
        private static readonly string ShopAddress = "303/3 Kalasin, Thailand 46220";

        public static void CreateReceipt(
            string filePath,
            List<CartItem> cart,
            decimal totalWithVAT,
            string customerName,
            string customerAddress,
            string taxId,          // เพิ่ม taxId
            string slipPath = null,
            string qrPath = null)
        {
            Document doc = new Document(PageSize.A4, 40, 40, 40, 40);

            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                PdfWriter.GetInstance(doc, fs);
                doc.Open();

                // ฟอนต์
                string fontPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources\\Fonts\\THSarabunNew.ttf");
                if (!File.Exists(fontPath))
                    throw new FileNotFoundException("ไม่พบไฟล์ฟอนต์ THSarabunNew.ttf");

                BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                Font fontNormal = new Font(bf, 12);
                Font fontBold = new Font(bf, 14, Font.BOLD);
                Font fontTitle = new Font(bf, 16, Font.BOLD);
                Font fontItalic = new Font(bf, 12, Font.ITALIC);
                Font fontBoldRed = new Font(bf, 12, Font.BOLDITALIC, BaseColor.RED);

                // หัวใบเสร็จ
                doc.Add(new Paragraph(ShopName, fontTitle) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph(ShopAddress, fontNormal) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph($"เลขประจำตัวผู้เสียภาษี: {taxId}", fontNormal) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("\n"));

                // ข้อมูลลูกค้า
                PdfPTable customerTable = new PdfPTable(2) { WidthPercentage = 100 };
                customerTable.SetWidths(new float[] { 20f, 80f });
                customerTable.AddCell(new PdfPCell(new Phrase("ชื่อลูกค้า:", fontBold)) { Border = Rectangle.NO_BORDER });
                customerTable.AddCell(new PdfPCell(new Phrase(customerName, fontNormal)) { Border = Rectangle.NO_BORDER });
                customerTable.AddCell(new PdfPCell(new Phrase("ที่อยู่จัดส่ง:", fontBold)) { Border = Rectangle.NO_BORDER });
                customerTable.AddCell(new PdfPCell(new Phrase(customerAddress, fontNormal)) { Border = Rectangle.NO_BORDER });
                customerTable.SpacingAfter = 10f;
                doc.Add(customerTable);

                // ตารางรายการสินค้า
                PdfPTable table = new PdfPTable(3) { WidthPercentage = 100 };
                table.SetWidths(new float[] { 50f, 15f, 20f });
                table.AddCell(new PdfPCell(new Phrase("สินค้า", fontBold)) { HorizontalAlignment = Element.ALIGN_CENTER, BackgroundColor = BaseColor.LIGHT_GRAY });
                table.AddCell(new PdfPCell(new Phrase("จำนวน", fontBold)) { HorizontalAlignment = Element.ALIGN_CENTER, BackgroundColor = BaseColor.LIGHT_GRAY });
                table.AddCell(new PdfPCell(new Phrase("ราคา (฿)", fontBold)) { HorizontalAlignment = Element.ALIGN_CENTER, BackgroundColor = BaseColor.LIGHT_GRAY });

                decimal totalBeforeVAT = 0m;
                foreach (var item in cart)
                {
                    decimal subtotal = item.Product.Price * item.Quantity;
                    totalBeforeVAT += subtotal;

                    table.AddCell(new PdfPCell(new Phrase(item.Product.Name, fontNormal)));
                    table.AddCell(new PdfPCell(new Phrase(item.Quantity.ToString(), fontNormal)) { HorizontalAlignment = Element.ALIGN_CENTER });
                    table.AddCell(new PdfPCell(new Phrase($"{subtotal:N2}", fontNormal)) { HorizontalAlignment = Element.ALIGN_RIGHT });
                }

                decimal vat = totalBeforeVAT * 0.07m;
                decimal shipping = 100m;
                decimal totalWithVATAndShipping = totalBeforeVAT + vat + shipping;

                table.AddCell(new PdfPCell(new Phrase("รวมราคาสินค้าทั้งหมด", fontBold)) { Colspan = 2, HorizontalAlignment = Element.ALIGN_RIGHT });
                table.AddCell(new PdfPCell(new Phrase($"{totalBeforeVAT:N2}", fontBold)) { HorizontalAlignment = Element.ALIGN_RIGHT });

                table.AddCell(new PdfPCell(new Phrase("VAT 7%", fontBold)) { Colspan = 2, HorizontalAlignment = Element.ALIGN_RIGHT });
                table.AddCell(new PdfPCell(new Phrase($"{vat:N2}", fontBold)) { HorizontalAlignment = Element.ALIGN_RIGHT });

                table.AddCell(new PdfPCell(new Phrase("ค่าจัดส่ง 100 บาท", fontBold)) { Colspan = 2, HorizontalAlignment = Element.ALIGN_RIGHT });
                table.AddCell(new PdfPCell(new Phrase($"{shipping:N2}", fontBold)) { HorizontalAlignment = Element.ALIGN_RIGHT });

                table.AddCell(new PdfPCell(new Phrase("รวมทั้งหมด", fontBold)) { Colspan = 2, HorizontalAlignment = Element.ALIGN_RIGHT });
                table.AddCell(new PdfPCell(new Phrase($"{totalWithVATAndShipping:N2}", fontBold)) { HorizontalAlignment = Element.ALIGN_RIGHT });

                table.SpacingAfter = 15f;
                doc.Add(table);

                // สลิปการชำระเงิน
                if (!string.IsNullOrEmpty(slipPath) && File.Exists(slipPath))
                {
                    iTextSharp.text.Image slipImage = iTextSharp.text.Image.GetInstance(slipPath);
                    slipImage.Alignment = Element.ALIGN_CENTER;
                    slipImage.ScaleToFit(200f, 200f);
                    doc.Add(new Paragraph("สลิปการชำระเงิน:", fontNormal));
                    doc.Add(slipImage);
                    doc.Add(new Paragraph("\n"));
                }

                // ขอบคุณลูกค้า
                doc.Add(new Paragraph("ขอบคุณที่ใช้บริการร้านเรา 🙏\nหากมีปัญหาหรือสินค้าได้รับความเสียหาย ติดต่อ: 0935539818", fontItalic) { Alignment = Element.ALIGN_CENTER });

                // ตราประทับร้าน
                doc.Add(new Paragraph("ยืนยันโดย: Ceramics Studio by CHOUCHOU 🛒", fontBoldRed) { Alignment = Element.ALIGN_CENTER });

                doc.Close();
            }
        }
    }
}
