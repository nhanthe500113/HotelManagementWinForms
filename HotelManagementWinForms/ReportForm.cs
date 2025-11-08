using HotelManagementWinForms.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelManagementWinForms
{
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            dtpFromDate.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpToDate.Value = DateTime.Now;
            LoadReport();
        }

        // ======== HÀM HIỂN THỊ DANH SÁCH HÓA ĐƠN ========
        private void LoadReport()
        {
            string query = @"
                SELECT 
                    i.InvoiceID, 
                    i.BookingID, 
                    c.FullName AS CustomerName, 
                    r.RoomName, 
                    i.InvoiceDate, 
                    i.TotalAmount
                FROM Invoice i
                JOIN Booking b ON i.BookingID = b.BookingID
                JOIN Customer c ON b.CustomerID = c.CustomerID
                JOIN Room r ON b.RoomID = r.RoomID
                WHERE i.InvoiceDate BETWEEN @FromDate AND @ToDate
                ORDER BY i.InvoiceDate DESC";

            SqlParameter[] parameters = {
                new SqlParameter("@FromDate", dtpFromDate.Value.Date),
                new SqlParameter("@ToDate", dtpToDate.Value.Date.AddDays(1).AddSeconds(-1))
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
            dgvReport.DataSource = dt;

            // Tính tổng doanh thu
            decimal total = 0;
            foreach (DataRow row in dt.Rows)
            {
                total += Convert.ToDecimal(row["TotalAmount"]);
            }

            txtTotal.Text = total.ToString("N0") + " VND";
        }

        // ======== NÚT LỌC THEO KHOẢNG NGÀY ========
        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        // ======== (TÙY CHỌN) XUẤT FILE EXCEL HOẶC PDF ========
        private void btnExport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng xuất báo cáo sẽ được thêm sau!");
        }
    }
}
