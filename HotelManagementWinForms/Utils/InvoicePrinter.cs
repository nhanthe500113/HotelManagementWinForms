using System;
using System.Data;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace HotelManagementWinForms
{
    public static class InvoicePrinter
    {
        public static void ExportToPDF(DataRow row, string filePath)
        {
            // Tạo thư mục chứa file nếu chưa có
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            // Tạo file PDF
            using (FileStream stream = new FileStream(filePath, FileMode.Create))
            {
                Document pdfDoc = new Document(PageSize.A4, 50, 50, 50, 50);
                PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();

                // Tiêu đề
                var titleFont = new Font(Font.FontFamily.HELVETICA, 18, Font.BOLD);
                pdfDoc.Add(new Paragraph("HÓA ĐƠN KHÁCH SẠN", titleFont));
                pdfDoc.Add(new Paragraph($"Ngày lập: {DateTime.Now:dd/MM/yyyy HH:mm}"));
                pdfDoc.Add(new Paragraph("--------------------------------------------------"));

                // Nội dung
                pdfDoc.Add(new Paragraph($"Khách hàng: {row["CustomerName"]}"));
                pdfDoc.Add(new Paragraph($"Phòng: {row["RoomName"]} ({row["RoomType"]})"));
                pdfDoc.Add(new Paragraph($"Ngày nhận: {Convert.ToDateTime(row["CheckInDate"]):dd/MM/yyyy}"));
                pdfDoc.Add(new Paragraph($"Ngày trả: {Convert.ToDateTime(row["CheckOutDate"]):dd/MM/yyyy}"));
                pdfDoc.Add(new Paragraph($"Tiền dịch vụ: {Convert.ToDecimal(row["ServiceTotal"]):N0} VND"));
                pdfDoc.Add(new Paragraph($"Tổng cộng: {Convert.ToDecimal(row["TotalAmount"]):N0} VND"));
                pdfDoc.Add(new Paragraph("--------------------------------------------------"));
                pdfDoc.Add(new Paragraph("Cảm ơn quý khách đã sử dụng dịch vụ!"));

                pdfDoc.Close();
            }
        }
    }
}
