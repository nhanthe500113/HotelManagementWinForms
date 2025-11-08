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
    public partial class AdminRegisterForm : Form
    {
        public AdminRegisterForm()
        {
            InitializeComponent();
            txtPassword.PasswordChar = '*';
        }

        private void AdminRegisterForm_Load(object sender, EventArgs e)
        {
            // Danh sách vai trò
            cboRole.Items.AddRange(new string[] { "Lễ tân", "Kế toán" });
            cboRole.SelectedIndex = 0;
        }

        // ======== NÚT ĐĂNG KÝ ========
        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string role = cboRole.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            // Kiểm tra trùng username
            string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
            SqlParameter[] checkParams = {
                new SqlParameter("@Username", username)
            };

            int exists = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams));
            if (exists > 0)
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!");
                return;
            }

            // Mã hóa mật khẩu cơ bản (bạn có thể thay bằng mã hóa thật sau)
            string passwordHash = password; // hoặc dùng BCrypt nếu muốn bảo mật hơn

            string insertQuery = @"
                INSERT INTO Users (Username, PasswordHash, FullName, Role)
                VALUES (@Username, @PasswordHash, @FullName, @Role)";

            SqlParameter[] parameters = {
                new SqlParameter("@Username", username),
                new SqlParameter("@PasswordHash", passwordHash),
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@Role", role)
            };

            int result = DatabaseHelper.ExecuteNonQuery(insertQuery, parameters);

            if (result > 0)
            {
                MessageBox.Show("Tạo tài khoản nhân viên thành công!");
                ClearFields();
            }
            else
            {
                MessageBox.Show("Không thể tạo tài khoản. Vui lòng thử lại!");
            }
        }

        // ======== XÓA TRẮNG FORM ========
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
            cboRole.SelectedIndex = 0;
        }
    }
}
