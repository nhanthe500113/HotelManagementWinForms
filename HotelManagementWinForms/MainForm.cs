using System;
using System.Windows.Forms;
using HotelManagementWinForms.DAL;
using HotelManagementWinForms.Models;

namespace HotelManagementWinForms
{
    public partial class MainForm : Form
    {
        private User currentUser;
        public MainForm(User user)
        {
            InitializeComponent();
            currentUser = user;

            lblWelcome.Text = $"Xin chào {user.FullName} ({user.Role})";

            // Nếu là khách hàng, ẩn nút quản lý
            if (user.Role == "Customer")
            {
                btnManageRooms.Visible = false;
                btnManageServices.Visible = false;
                btnAccountManage.Visible = false;
                btnInvoices.Visible = false;
                btnExport.Visible = false;
                btnManageCustomer.Visible = false;
            }

            else  if (user.Role == "Lễ tân")
            {
                btnManageRooms.Visible = false;
                btnManageServices.Visible = false;
                btnAccountManage.Visible = false;
                btnExport.Visible = false;
                btnManageCustomer.Visible = false;
            }

            else if (user.Role == "Kế toán")
            {
                btnManageRooms.Visible = false;
                btnManageServices.Visible = false;
                btnAccountManage.Visible = false;
                btnInvoices.Visible = false;
                btnManageCustomer.Visible = false;
                btnBookRoom.Visible = false;

            }
        }

        private void LoadRooms()
        {
            try
            {
                string query = "SELECT * FROM Room";
                dgvRoom.DataSource = DatabaseHelper.ExecuteQuery(query);
                // Ẩn cột RoomID nếu không cần hiển thị (tùy chọn)
                if (dgvRoom.Columns["RoomID"] != null)
                    dgvRoom.Columns["RoomID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load danh sách phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadRooms();
        }

        private void btnManageRooms_Click(object sender, EventArgs e)
        {
            RoomForm roomForm = new RoomForm(currentUser);
            roomForm.DataUpdated += LoadRooms; // 👉 Khi RoomForm báo có thay đổi, gọi lại hàm này
            roomForm.ShowDialog();
        }

        private void btnManageServices_Click(object sender, EventArgs e)
        {
            var serviceForm = new ServiceForm(currentUser);
            serviceForm.ShowDialog();
            this.Show(); // Quay lại MainForm sau khi đóng ServiceForm
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
           
        }

        private void btnBookRoom_Click(object sender, EventArgs e)
        {
            var f = new BookingForm();
            f.ShowDialog();
        }

        private void btnManageCustomer_Click(object sender, EventArgs e)
        {
            var f = new CustomerForm();
            f.ShowDialog();
        }

        private void btnInvoices_Click(object sender, EventArgs e)
        {
            var f = new InvoiceForm();
            f.ShowDialog();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            var f = new ReportForm();
            f.ShowDialog();
        }

        private void btnAccountManage_Click(object sender, EventArgs e)
        {
            var f = new UserManagementForm();
            f.ShowDialog();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            var f = new ChangePasswordForm(currentUser);
            f.ShowDialog();
        }
    }
}
