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
using HotelManagementWinForms;

namespace HotelManagementWinForms
{
    public partial class LoginForm : Form
    {
        private readonly UserDAL userDAL = new UserDAL();

        public LoginForm()
        {
            InitializeComponent();
            txtUsername.Width = 200;
            txtPassword.Width = 200;          // Đặt chiều rộng ô nhập
            txtPassword.PasswordChar = '*';   // Ẩn ký tự bằng dấu sao
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            User user = userDAL.Login(username, password);
            if (user != null)
            {
                MessageBox.Show($"Xin chào {user.FullName}! Vai trò: {user.Role}");

                // Ẩn form đăng nhập, mở form chính
                this.Hide();
                MainForm main = new MainForm(user);
                main.Show();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!");
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm regForm = new RegisterForm();
            regForm.ShowDialog();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}