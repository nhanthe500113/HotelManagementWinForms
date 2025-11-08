using System;
using System.Data;
using System.Data.SqlClient;
using HotelManagementWinForms.Models;

namespace HotelManagementWinForms.DAL
{
    public class UserDAL
    {
        // Đăng ký người dùng mới
        public bool Register(User user)
        {
            string query = "INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES (@Username, @PasswordHash, @FullName, @Role)";
            SqlParameter[] parameters = {
                new SqlParameter("@Username", user.Username),
                new SqlParameter("@PasswordHash", user.PasswordHash),
                new SqlParameter("@FullName", user.FullName),
                new SqlParameter("@Role", user.Role)
            };

            int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool UpdatePassword(int userId, string newPassword)
        {
            string query = "UPDATE Users SET PasswordHash = @PasswordHash WHERE UserID = @UserID";

            SqlParameter[] parameters =
            {
                new SqlParameter("@PasswordHash", newPassword),
                new SqlParameter("@UserID", userId)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        // Đăng nhập: kiểm tra username & password
        public User Login(string username, string password)
        {
            string query = "SELECT * FROM Users WHERE Username=@Username AND PasswordHash=@PasswordHash";
            SqlParameter[] parameters = {
                new SqlParameter("@Username", username),
                new SqlParameter("@PasswordHash", password)
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            return new User
            {
                UserID = Convert.ToInt32(row["UserID"]),
                Username = row["Username"].ToString(),
                FullName = row["FullName"].ToString(),
                Role = row["Role"].ToString(),
                PasswordHash = row["PasswordHash"].ToString(),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"])
            };
        }
    }
}
