using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using HotelManagementWinForms.DAL;  // để dùng DatabaseHelper
using HotelManagementWinForms.Models;

namespace HotelManagementWinForms
{
    public partial class RoomForm : Form
    {
        private User currentUser;
        public event Action DataUpdated;
        public RoomForm(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void RoomForm_Load(object sender, EventArgs e)
        {
            LoadRooms();
            txtStatus.Text = "Trống";  // Default khi load form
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

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadRooms();  // Refresh
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtRoomName.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên phòng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRoomName.Focus();
                    return;
                }
                if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Giá phòng phải là số lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrice.Focus();
                    return;
                }
                string status = string.IsNullOrWhiteSpace(txtStatus.Text) ? "Trống" : txtStatus.Text.Trim();

                string query = "INSERT INTO Room (RoomName, RoomType, Price, Status) VALUES (@name, @type, @price, @status)";
                SqlParameter[] parameters = {
                    new SqlParameter("@name", SqlDbType.NVarChar) { Value = txtRoomName.Text.Trim() },
                    new SqlParameter("@type", SqlDbType.NVarChar) { Value = txtRoomType.Text.Trim() },
                    new SqlParameter("@price", SqlDbType.Decimal) { Value = price },
                    new SqlParameter("@status", SqlDbType.NVarChar) { Value = status }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Đã thêm phòng mới thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearTextBoxes();
                    LoadRooms();
                    DataUpdated?.Invoke();
                }
                else
                {
                    MessageBox.Show("Không thể thêm phòng. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvRoom.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một phòng từ danh sách để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validation
                if (string.IsNullOrWhiteSpace(txtRoomName.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên phòng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Giá phòng phải là số lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = Convert.ToInt32(dgvRoom.CurrentRow.Cells["RoomID"].Value);

                string query = "UPDATE Room SET RoomName=@name, RoomType=@type, Price=@price, Status=@status WHERE RoomID=@id";
                SqlParameter[] parameters = {
                    new SqlParameter("@name", SqlDbType.NVarChar) { Value = txtRoomName.Text.Trim() },
                    new SqlParameter("@type", SqlDbType.NVarChar) { Value = txtRoomType.Text.Trim() },
                    new SqlParameter("@price", SqlDbType.Decimal) { Value = price },
                    new SqlParameter("@status", SqlDbType.NVarChar) { Value = txtStatus.Text.Trim() },
                    new SqlParameter("@id", SqlDbType.Int) { Value = id }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Đã cập nhật phòng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRooms();
                    DataUpdated?.Invoke();
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật phòng (có thể không thay đổi gì).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvRoom.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một phòng từ danh sách để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = Convert.ToInt32(dgvRoom.CurrentRow.Cells["RoomID"].Value);
                string roomName = dgvRoom.CurrentRow.Cells["RoomName"].Value.ToString();

                // Check nếu phòng đang có Booking active (Status != 'Đã trả')
                string checkQuery = "SELECT COUNT(*) FROM Booking WHERE RoomID = @id AND Status != N'Đã trả'";
                SqlParameter[] checkParams = { new SqlParameter("@id", SqlDbType.Int) { Value = id } };
                int activeBookings = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams));

                if (activeBookings > 0)
                {
                    MessageBox.Show($"Phòng '{roomName}' đang có khách lưu trú hoặc booking chưa hoàn tất. Không thể xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Confirmation
                DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa phòng '{roomName}'?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                string query = "DELETE FROM Room WHERE RoomID = @id";
                SqlParameter[] parameters = { new SqlParameter("@id", SqlDbType.Int) { Value = id } };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Đã xóa phòng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearTextBoxes();
                    LoadRooms();
                    DataUpdated?.Invoke();
                }
                else
                {
                    MessageBox.Show("Không thể xóa phòng. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvRoom_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvRoom.Rows[e.RowIndex];
                    txtRoomName.Text = row.Cells["RoomName"].Value?.ToString() ?? "";
                    txtRoomType.Text = row.Cells["RoomType"].Value?.ToString() ?? "";
                    txtPrice.Text = row.Cells["Price"].Value?.ToString() ?? "";
                    txtStatus.Text = row.Cells["Status"].Value?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Helper: Clear các TextBox
        private void ClearTextBoxes()
        {
            txtRoomName.Clear();
            txtRoomType.Clear();
            txtPrice.Clear();
            txtStatus.Text = "Trống";
            dgvRoom.ClearSelection();  // Bỏ chọn row
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}