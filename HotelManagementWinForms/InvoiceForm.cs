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
    public partial class InvoiceForm : Form
    {
        public InvoiceForm()
        {
            InitializeComponent();
        }

        private void InvoiceForm_Load(object sender, EventArgs e)
        {
            LoadBookingList();
            dtpInvoiceDate.Value = DateTime.Now;
        }

        // ======== HIỂN THỊ DANH SÁCH BOOKING LÊN COMBOBOX ========
        private void LoadBookingList()
        {
            string query = "SELECT BookingID FROM Booking";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);

            cboBookingID.DataSource = dt;
            cboBookingID.DisplayMember = "BookingID";
            cboBookingID.ValueMember = "BookingID";
            cboBookingID.SelectedIndex = -1;
        }

        // ======== TỰ ĐỘNG ĐIỀN THÔNG TIN KHI CHỌN BOOKING ========
        private void cboBookingID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboBookingID.SelectedValue == null) return;

            if (!int.TryParse(cboBookingID.SelectedValue.ToString(), out int bookingID))
                return;

            string query = @"
    SELECT 
    c.FullName AS CustomerName,
    r.RoomName,
    ISNULL(b.TotalAmount, 0) AS TotalAmount
FROM Booking b
JOIN Customer c ON b.CustomerID = c.CustomerID
JOIN Room r ON b.RoomID = r.RoomID
WHERE b.BookingID = @BookingID;

";



            SqlParameter[] parameters = {
                new SqlParameter("@BookingID", bookingID)
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                txtCustomerName.Text = dt.Rows[0]["CustomerName"].ToString();
                txtRoomName.Text = dt.Rows[0]["RoomName"].ToString();
                txtTotalAmount.Text = dt.Rows[0]["TotalAmount"].ToString();
            }
        }

        // ======== THÊM HÓA ĐƠN ========
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboBookingID.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn mã đặt phòng!");
                return;
            }

            int bookingID = Convert.ToInt32(cboBookingID.SelectedValue);
            DateTime invoiceDate = dtpInvoiceDate.Value;
            decimal totalAmount = decimal.Parse(txtTotalAmount.Text);

            string query = @"INSERT INTO Invoice (BookingID, InvoiceDate, TotalAmount)
                             VALUES (@BookingID, @InvoiceDate, @TotalAmount)";

            SqlParameter[] parameters = {
                new SqlParameter("@BookingID", bookingID),
                new SqlParameter("@InvoiceDate", invoiceDate),
                new SqlParameter("@TotalAmount", totalAmount)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            if (rows > 0)
                MessageBox.Show("Thêm hóa đơn thành công!");
            else
                MessageBox.Show("Thêm hóa đơn thất bại!");
        }

        // ======== CẬP NHẬT HÓA ĐƠN ========
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInvoiceID.Text))
            {
                MessageBox.Show("Chưa nhập mã hóa đơn để cập nhật!");
                return;
            }

            int invoiceID = int.Parse(txtInvoiceID.Text);
            DateTime invoiceDate = dtpInvoiceDate.Value;
            decimal totalAmount = decimal.Parse(txtTotalAmount.Text);

            string query = @"UPDATE Invoice 
                             SET InvoiceDate = @InvoiceDate, TotalAmount = @TotalAmount
                             WHERE InvoiceID = @InvoiceID";

            SqlParameter[] parameters = {
                new SqlParameter("@InvoiceDate", invoiceDate),
                new SqlParameter("@TotalAmount", totalAmount),
                new SqlParameter("@InvoiceID", invoiceID)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            if (rows > 0)
                MessageBox.Show("Cập nhật hóa đơn thành công!");
            else
                MessageBox.Show("Cập nhật thất bại!");
        }

        // ======== XÓA HÓA ĐƠN ========
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInvoiceID.Text))
            {
                MessageBox.Show("Chưa nhập mã hóa đơn cần xóa!");
                return;
            }

            int invoiceID = int.Parse(txtInvoiceID.Text);

            string query = "DELETE FROM Invoice WHERE InvoiceID = @InvoiceID";
            SqlParameter[] parameters = { new SqlParameter("@InvoiceID", invoiceID) };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            if (rows > 0)
                MessageBox.Show("Xóa hóa đơn thành công!");
            else
                MessageBox.Show("Xóa hóa đơn thất bại!");
        }

        // ======== LÀM MỚI FORM ========
        private void btnClear_Click(object sender, EventArgs e)
        {
            cboBookingID.SelectedIndex = -1;
            txtCustomerName.Clear();
            txtRoomName.Clear();
            txtTotalAmount.Clear();
            txtInvoiceID.Clear();
            dtpInvoiceDate.Value = DateTime.Now;
        }

        // ======== IN HOẶC XUẤT HÓA ĐƠN (tạm thời là thông báo) ========
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (cboBookingID.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn mã đặt phòng để in hóa đơn.");
                return;
            }

            int bookingID = Convert.ToInt32(cboBookingID.SelectedValue);

            try
            {
                string query = @"
        SELECT 
            c.FullName AS CustomerName,
            r.RoomName,
            r.RoomType,
            b.CheckInDate,
            b.CheckOutDate,
            ISNULL(SUM(bd.SubTotal), 0) AS ServiceTotal,
            b.TotalAmount
        FROM Booking b
        JOIN Customer c ON b.CustomerID = c.CustomerID
        JOIN Room r ON b.RoomID = r.RoomID
        LEFT JOIN BookingDetail bd ON bd.BookingID = b.BookingID
        WHERE b.BookingID = @BookingID
        GROUP BY c.FullName, r.RoomName, r.RoomType, b.CheckInDate, b.CheckOutDate, b.TotalAmount";

                SqlParameter[] parameters = { new SqlParameter("@BookingID", bookingID) };
                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    string filePath = $@"C:\HotelInvoices\Invoice_{bookingID}.pdf";
                    InvoicePrinter.ExportToPDF(dt.Rows[0], filePath);

                    MessageBox.Show($"Đã xuất hóa đơn ra file PDF:\n{filePath}");
                }
                else
                {
                    MessageBox.Show("Không tìm thấy dữ liệu hóa đơn.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi in hóa đơn: " + ex.Message);
            }
        }
    }
}
