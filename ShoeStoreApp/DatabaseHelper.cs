using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace ShoeStoreApp
{
    public static class DatabaseHelper
    {
        private static string connString = @"Data Source=DESKTOP-5MR1N4T;Initial Catalog=ShoeStoreDBV;Integrated Security=True";

        public static DataTable ExecuteQuery(string query)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                try
                {
                    adapter.Fill(dt);
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Ошибка БД: " + ex.Message);
                }
                return dt;
            }
        }
    }
}
