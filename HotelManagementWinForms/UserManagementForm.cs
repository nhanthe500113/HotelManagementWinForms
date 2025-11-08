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
    public partial class UserManagementForm : Form
    {
        public UserManagementForm()
        {
            InitializeComponent();
        }

        private void UserManagementForm_Load(object sender, EventArgs e)
        {
            LoadUserList();
        }

        private void LoadUserList(string keyword = "")
        {
            string query = "SELECT UserID, Username, Role FROM Users";

            if (!string.IsNullOrEmpty(keyword))
                query += " WHERE Username LIKE @Keyword";

            SqlParameter[] parameters = null;
            if (!string.IsNullOrEmpty(keyword))
                parameters = new SqlParameter[]
                {
                    new SqlParameter("@Keyword", "%" + keyword + "%")
                };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
            dgvUsers.DataSource = dt;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadUserList(txtSearch.Text.Trim());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AdminRegisterForm frm = new AdminRegisterForm();
            frm.FormClosed += (s, args) => LoadUserList();
            frm.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa.");
                return;
            }

            int userId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);

            if (MessageBox.Show("Bạn có chắc muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string query = "DELETE FROM Users WHERE UserID = @UserID";
                SqlParameter[] parameters = { new SqlParameter("@UserID", userId) };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Đã xóa tài khoản.");
                LoadUserList();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa.");
                return;
            }

            int userId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
            string username = dgvUsers.CurrentRow.Cells["Username"].Value.ToString();
            string role = dgvUsers.CurrentRow.Cells["Role"].Value.ToString();

            EditUserForm editForm = new EditUserForm(userId);
            editForm.FormClosed += (s, args) => LoadUserList();
            editForm.ShowDialog();
        }
    }
}
