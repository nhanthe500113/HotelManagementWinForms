using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using HotelManagementWinForms.Models;

namespace HotelManagementWinForms.DAL
{
    public class ServiceDAL
    {
        public DataTable GetAllServices()
        {
            string query = "SELECT * FROM Service";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public bool AddService(Service service)
        {
            string query = "INSERT INTO Service (ServiceName, Price) VALUES (@ServiceName, @Price)";
            SqlParameter[] parameters = {
                new SqlParameter("@ServiceName", service.ServiceName), 
                new SqlParameter("@Price", service.Price)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateService(Service service)
        {
            string query = "UPDATE Service SET ServiceName=@ServiceName, Price=@Price WHERE ServiceID=@ServiceID";
            SqlParameter[] parameters = {
                new SqlParameter("@ServiceID", service.ServiceID),
                new SqlParameter("@ServiceName", service.ServiceName),
                new SqlParameter("@Price", service.Price)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteService(int serviceId)
        {
            string query = "DELETE FROM Service WHERE ServiceID=@ServiceID";
            SqlParameter[] parameters = {
                new SqlParameter("@ServiceID", serviceId)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}

