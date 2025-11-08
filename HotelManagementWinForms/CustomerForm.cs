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
    public partial class CustomerForm : Form
    {
        public CustomerForm()
        {
            InitializeComponent();
            LoadCustomers();

        }

        private void LoadCustomers()
        {
            string query = "SELECT * FROM Customer";
            dgvCustomers.DataSource = DatabaseHelper.ExecuteQuery(query);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtFullName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!");
                return;
            }

            string query = "INSERT INTO Customer (FullName, Phone, CCCD, Address) VALUES (@FullName, @Phone, @CCCD, @Address)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@FullName", name),
                new SqlParameter("@Phone", txtPhone.Text.Trim()),
                new SqlParameter("@CCCD", txtCCCD.Text.Trim()),
                new SqlParameter("@Address", txtAddress.Text.Trim())
            };

            DatabaseHelper.ExecuteNonQuery(query, parameters);
            MessageBox.Show("Thêm khách hàng thành công!");
            LoadCustomers();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtCCCD.Text = row.Cells["CCCD"].Value.ToString();
                txtAddress.Text = row.Cells["Address"].Value.ToString();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["CustomerID"].Value);
            string query = "UPDATE Customer SET FullName=@FullName, Phone=@Phone, CCCD=@CCCD, Address=@Address WHERE CustomerID=@CustomerID";
            SqlParameter[] parameters =
            {
                new SqlParameter("@FullName", txtFullName.Text.Trim()),
                new SqlParameter("@Phone", txtPhone.Text.Trim()),
                new SqlParameter("@CCCD", txtCCCD.Text.Trim()),
                new SqlParameter("@Address", txtAddress.Text.Trim()),
                new SqlParameter("@CustomerID", id)
            };

            DatabaseHelper.ExecuteNonQuery(query, parameters);
            MessageBox.Show("Cập nhật thành công!");
            LoadCustomers();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["CustomerID"].Value);
            if (MessageBox.Show("Bạn có chắc muốn xóa khách này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string query = "DELETE FROM Customer WHERE CustomerID=@CustomerID";
                DatabaseHelper.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@CustomerID", id)
                });

                MessageBox.Show("Xóa thành công!");
                LoadCustomers();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtFullName.Clear();
            txtPhone.Clear();
            txtCCCD.Clear();
            txtAddress.Clear();
            LoadCustomers();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Customer WHERE 1=1";
            List<SqlParameter> parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                query += " AND FullName LIKE @FullName";
                parameters.Add(new SqlParameter("@FullName", "%" + txtFullName.Text.Trim() + "%"));
            }

            if (!string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                query += " AND Phone LIKE @Phone";
                parameters.Add(new SqlParameter("@Phone", "%" + txtPhone.Text.Trim() + "%"));
            }

            if (!string.IsNullOrWhiteSpace(txtCCCD.Text))
            {
                query += " AND CCCD LIKE @CCCD";
                parameters.Add(new SqlParameter("@CCCD", "%" + txtCCCD.Text.Trim() + "%"));
            }

            if (!string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                query += " AND Address LIKE @Address";
                parameters.Add(new SqlParameter("@Address", "%" + txtAddress.Text.Trim() + "%"));
            }

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters.ToArray());
            dgvCustomers.DataSource = dt;

            if (dt.Rows.Count == 0)
                MessageBox.Show("Không tìm thấy khách hàng nào phù hợp!");
        }
    }
}
