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
    public partial class EditUserForm : Form
    {
        private int userId; // ID của user đang chỉnh sửa

        public EditUserForm(int selectedUserId)
        {
            InitializeComponent();
            userId = selectedUserId;
        }

        private void EditUserForm_Load(object sender, EventArgs e)
        {
            LoadRoleComboBox();
            LoadUserInfo();
        }

        // ======== HIỂN THỊ DANH SÁCH VAI TRÒ ========
        private void LoadRoleComboBox()
        {
            cboRole.Items.Clear();
            cboRole.Items.Add("Lễ tân");
            cboRole.Items.Add("Kế toán");
        }

        // ======== LẤY THÔNG TIN USER THEO ID ========
        private void LoadUserInfo()
        {
            string query = "SELECT * FROM [Users] WHERE UserID = @UserID";
            SqlParameter[] parameters = { new SqlParameter("@UserID", userId) };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
            if (dt.Rows.Count > 0)
            {
                txtUserID.Text = dt.Rows[0]["UserID"].ToString();
                txtUsername.Text = dt.Rows[0]["Username"].ToString();
                cboRole.Text = dt.Rows[0]["Role"].ToString();
            }
        }

        // ======== LƯU THAY ĐỔI ========
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Tên đăng nhập không được để trống!");
                return;
            }

            string username = txtUsername.Text.Trim();
            string role = cboRole.Text;
            string password = txtPassword.Text.Trim();

            string query;
            SqlParameter[] parameters;

            if (!string.IsNullOrEmpty(password))
            {
                // Nếu có nhập mật khẩu mới
                query = @"UPDATE [User] 
                          SET Username = @Username, Password = @Password, Role = @Role 
                          WHERE UserID = @UserID";
                parameters = new SqlParameter[]
                {
                    new SqlParameter("@Username", username),
                    new SqlParameter("@Password", password),
                    new SqlParameter("@Role", role),
                    new SqlParameter("@UserID", userId)
                };
            }
            else
            {
                // Nếu không thay đổi mật khẩu
                query = @"UPDATE [User] 
                          SET Username = @Username, Role = @Role 
                          WHERE UserID = @UserID";
                parameters = new SqlParameter[]
                {
                    new SqlParameter("@Username", username),
                    new SqlParameter("@Role", role),
                    new SqlParameter("@UserID", userId)
                };
            }

            int result = DatabaseHelper.ExecuteNonQuery(query, parameters);

            if (result > 0)
            {
                MessageBox.Show("Cập nhật người dùng thành công!");
                this.DialogResult = DialogResult.OK; // để UserManagementForm biết reload lại
                this.Close();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!");
            }
        }

        // ======== HỦY BỎ ========
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
