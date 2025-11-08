using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelManagementWinForms.DAL;
using HotelManagementWinForms.Models;

namespace HotelManagementWinForms
{
    public partial class RegisterForm : Form
    {
        private readonly UserDAL userDAL = new UserDAL();

        public RegisterForm()
        {
            InitializeComponent();
            txtUsername.Width = 200;
            txtPassword.Width = 200;          // Đặt chiều rộng ô nhập
            txtPassword.PasswordChar = '*';   // Ẩn ký tự bằng dấu sao
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string fullname = txtFullName.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            User newUser = new User
            {
                Username = username,
                PasswordHash = password,
                FullName = fullname,
                Role = "Customer"
            };

            if (userDAL.Register(newUser))
            {
                MessageBox.Show("Đăng ký thành công! Bạn có thể đăng nhập ngay.");
                this.Close();
            }
            else
            {
                MessageBox.Show("Đăng ký thất bại. Tên đăng nhập có thể đã tồn tại.");
            }
        }
    }
}

