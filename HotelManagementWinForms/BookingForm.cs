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
    public partial class BookingForm : Form
    {
        private int selectedCustomerId = -1;

        public BookingForm()
        {
            InitializeComponent();
            LoadAvailableRooms();
            LoadServices();
        }

        private void LoadAvailableRooms()
        {
            string query = "SELECT RoomID, RoomName FROM Room WHERE Status = N'Trống'";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            cmbRoom.DataSource = dt;
            cmbRoom.DisplayMember = "RoomName";
            cmbRoom.ValueMember = "RoomID";
        }

        private void LoadServices()
        {
            string query = "SELECT ServiceID, ServiceName, Price FROM Service";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            dgvServices.DataSource = dt;
            dgvServices.Columns["ServiceID"].Visible = false;
            dgvServices.Columns.Add(new DataGridViewCheckBoxColumn()
            {
                HeaderText = "Chọn",
                Name = "Selected"
            });
        }

        private void btnFindCustomer_Click(object sender, EventArgs e)
        {
            string phone = txtPhone.Text.Trim();
            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Vui lòng nhập SĐT để tìm khách hàng!");
                return;
            }

            string query = "SELECT * FROM Customer WHERE Phone = @Phone";
            SqlParameter[] parameters = { new SqlParameter("@Phone", phone) };
            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                selectedCustomerId = Convert.ToInt32(row["CustomerID"]);
                txtFullName.Text = row["FullName"].ToString();
                txtCCCD.Text = row["CCCD"].ToString();
                txtAddress.Text = row["Address"].ToString();
            }
            else
            {
                MessageBox.Show("Không tìm thấy khách hàng!");
            }
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            if (txtFullName.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập họ tên khách hàng!");
                return;
            }

            string query = @"INSERT INTO Customer(FullName, Phone, CCCD, Address)
                             VALUES (@FullName, @Phone, @CCCD, @Address);
                             SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters =
            {
                new SqlParameter("@FullName", txtFullName.Text),
                new SqlParameter("@Phone", txtPhone.Text),
                new SqlParameter("@CCCD", txtCCCD.Text),
                new SqlParameter("@Address", txtAddress.Text)
            };

            object newId = DatabaseHelper.ExecuteScalar(query, parameters);
            selectedCustomerId = Convert.ToInt32(newId);
            MessageBox.Show("Đã thêm khách hàng mới!");
        }

        private void btnBookRoom_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == -1)
            {
                MessageBox.Show("Vui lòng chọn hoặc thêm khách hàng!");
                return;
            }

            int roomId = Convert.ToInt32(cmbRoom.SelectedValue);
            DateTime checkIn = dtpCheckIn.Value;
            DateTime checkOut = dtpCheckOut.Value;

            if (checkOut <= checkIn)
            {
                MessageBox.Show("Ngày trả phòng phải sau ngày nhận phòng!");
                return;
            }

            decimal totalAmount = 0;
            List<(int serviceId, decimal price)> selectedServices = new List<(int, decimal)>();

            foreach (DataGridViewRow row in dgvServices.Rows)
            {
                bool isSelected = Convert.ToBoolean(row.Cells["Selected"].Value ?? false);
                if (isSelected)
                {
                    int serviceId = Convert.ToInt32(row.Cells["ServiceID"].Value);
                    decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                    selectedServices.Add((serviceId, price));
                    totalAmount += price;
                }
            }

            // Lấy giá phòng
            string priceQuery = "SELECT Price FROM Room WHERE RoomID = @RoomID";
            SqlParameter[] priceParam = { new SqlParameter("@RoomID", roomId) };
            decimal roomPrice = Convert.ToDecimal(DatabaseHelper.ExecuteScalar(priceQuery, priceParam));
            totalAmount += roomPrice;

            // Thêm booking
            string insertBooking = @"INSERT INTO Booking(RoomID, CustomerID, CheckInDate, CheckOutDate, TotalAmount, Status)
                                     VALUES (@RoomID, @CustomerID, @CheckInDate, @CheckOutDate, @TotalAmount, N'Đang ở');
                                     SELECT SCOPE_IDENTITY();";

            SqlParameter[] bookingParams =
            {
                new SqlParameter("@RoomID", roomId),
                new SqlParameter("@CustomerID", selectedCustomerId),
                new SqlParameter("@CheckInDate", checkIn),
                new SqlParameter("@CheckOutDate", checkOut),
                new SqlParameter("@TotalAmount", totalAmount)
            };

            int bookingId = Convert.ToInt32(DatabaseHelper.ExecuteScalar(insertBooking, bookingParams));

            // Thêm chi tiết dịch vụ
            foreach (var (serviceId, price) in selectedServices)
            {
                string insertDetail = @"INSERT INTO BookingDetail(BookingID, ServiceID, Quantity, SubTotal)
                                        VALUES (@BookingID, @ServiceID, 1, @SubTotal)";
                SqlParameter[] detailParams =
                {
                    new SqlParameter("@BookingID", bookingId),
                    new SqlParameter("@ServiceID", serviceId),
                    new SqlParameter("@SubTotal", price)
                };
                DatabaseHelper.ExecuteNonQuery(insertDetail, detailParams);
            }

            
            // Cập nhật trạng thái phòng
            string updateRoom = "UPDATE Room SET Status = N'Đang thuê' WHERE RoomID = @RoomID";
            SqlParameter[] updateParams = { new SqlParameter("@RoomID", roomId) };
            DatabaseHelper.ExecuteNonQuery(updateRoom, updateParams);


            MessageBox.Show("Đặt phòng thành công!");
            LoadAvailableRooms();
        }
    }
}
