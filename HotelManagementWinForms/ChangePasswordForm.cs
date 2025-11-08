using HotelManagementWinForms.DAL;
using HotelManagementWinForms.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelManagementWinForms
{
    public partial class ChangePasswordForm : Form
    {
        private readonly UserDAL userDAL = new UserDAL();
        private readonly User currentUser;

        public ChangePasswordForm(User user)
        {
            InitializeComponent();
            currentUser = user;

            txtOldPass.PasswordChar = '*';
            txtNewPass.PasswordChar = '*';
            txtConfirmPass.PasswordChar = '*';
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            string oldPass = txtOldPass.Text.Trim();
            string newPass = txtNewPass.Text.Trim();
            string confirmPass = txtConfirmPass.Text.Trim();

            // 1️⃣ Kiểm tra rỗng
            if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            // 2️⃣ Kiểm tra mật khẩu cũ có đúng không
            User checkUser = userDAL.Login(currentUser.Username, oldPass);
            if (checkUser == null)
            {
                MessageBox.Show("Mật khẩu cũ không đúng!");
                return;
            }

            // 3️⃣ Kiểm tra mật khẩu mới trùng xác nhận
            if (newPass != confirmPass)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!");
                return;
            }

            // 4️⃣ Cập nhật mật khẩu trong database
            bool success = userDAL.UpdatePassword(currentUser.UserID, newPass);
            if (success)
            {
                MessageBox.Show("Đổi mật khẩu thành công!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Lỗi khi cập nhật mật khẩu!");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
