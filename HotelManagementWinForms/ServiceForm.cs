using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using HotelManagementWinForms.DAL;
using HotelManagementWinForms.Models;

namespace HotelManagementWinForms
{
    public partial class ServiceForm : Form
    {
        private User currentUser;

        public ServiceForm(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void ServiceForm_Load(object sender, EventArgs e)
        {
            LoadServices();
        }

        private void LoadServices()
        {
            try
            {
                string query = "SELECT * FROM Service";
                dgvServices.DataSource = DatabaseHelper.ExecuteQuery(query);
                dgvServices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dgvServices.Columns["ServiceID"] != null)
                    dgvServices.Columns["ServiceID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách dịch vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra nhập liệu
                if (string.IsNullOrWhiteSpace(txtServiceName.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên dịch vụ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtServiceName.Focus();
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Giá dịch vụ phải là số lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrice.Focus();
                    return;
                }

                string query = "INSERT INTO Service (ServiceName, Price) VALUES (@name, @price)";
                SqlParameter[] parameters =
                {
                    new SqlParameter("@name", SqlDbType.NVarChar) { Value = txtServiceName.Text.Trim() },
                    new SqlParameter("@price", SqlDbType.Decimal) { Value = price }
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Thêm dịch vụ thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearTextBoxes();
                    LoadServices();
                }
                else
                    MessageBox.Show("Không thể thêm dịch vụ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dịch vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvServices.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn dịch vụ để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Giá dịch vụ phải là số lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = Convert.ToInt32(dgvServices.CurrentRow.Cells["ServiceID"].Value);

                string query = "UPDATE Service SET ServiceName = @name, Price = @price WHERE ServiceID = @id";
                SqlParameter[] parameters =
                {
                    new SqlParameter("@name", SqlDbType.NVarChar) { Value = txtServiceName.Text.Trim() },
                    new SqlParameter("@price", SqlDbType.Decimal) { Value = price },
                    new SqlParameter("@id", SqlDbType.Int) { Value = id }
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Cập nhật dịch vụ thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadServices();
                }
                else
                    MessageBox.Show("Không thể cập nhật dịch vụ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật dịch vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvServices.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn dịch vụ để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = Convert.ToInt32(dgvServices.CurrentRow.Cells["ServiceID"].Value);
                string name = dgvServices.CurrentRow.Cells["ServiceName"].Value.ToString();

                DialogResult result = MessageBox.Show($"Bạn có chắc muốn xóa dịch vụ '{name}'?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                string query = "DELETE FROM Service WHERE ServiceID = @id";
                SqlParameter[] parameters = { new SqlParameter("@id", SqlDbType.Int) { Value = id } };

                int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rows > 0)
                {
                    MessageBox.Show("Đã xóa dịch vụ thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearTextBoxes();
                    LoadServices();
                }
                else
                    MessageBox.Show("Không thể xóa dịch vụ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa dịch vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvServices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvServices.Rows[e.RowIndex];
                    txtServiceName.Text = row.Cells["ServiceName"].Value?.ToString() ?? "";
                    txtPrice.Text = row.Cells["Price"].Value?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn dịch vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ClearTextBoxes();
            LoadServices();
        }

        private void ClearTextBoxes()
        {
            txtServiceName.Clear();
            txtPrice.Clear();
            dgvServices.ClearSelection();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
