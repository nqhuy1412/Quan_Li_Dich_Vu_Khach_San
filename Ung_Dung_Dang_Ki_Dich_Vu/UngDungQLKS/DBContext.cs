using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UngDungQLKS
{
    internal class DBContext
    {
        // THAY ĐỔI CHUỖI KẾT NỐI THEO SERVER CỦA BẠN
        // Ví dụ sử dụng Windows Authentication và Database QLKS
        private const string connectionString = "Data Source=DESKTOP-TNCJ88D\\SQLEXPRESS;Initial Catalog=QLKS;User ID=sa;Password=***********";
        // Nếu dùng SQL Server Authentication: "Data Source=.; Initial Catalog=QLKS; User ID=sa; Password=matkhau;"

        /// <summary>
        /// Thực thi câu lệnh SELECT và trả về DataTable.
        /// </summary>
        public static DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);

                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(data);
            }
            return data;
        }

        /// <summary>
        /// Thực thi câu lệnh INSERT, UPDATE, DELETE hoặc Stored Procedure.
        /// </summary>
        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);

                // Nếu tên query bắt đầu bằng 'sp_', coi đó là Stored Procedure
                if (query.Trim().StartsWith("sp_", StringComparison.OrdinalIgnoreCase))
                {
                    command.CommandType = CommandType.StoredProcedure;
                }

                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                rowsAffected = command.ExecuteNonQuery();
            }
            return rowsAffected;
        }

        /// <summary>
        /// Thực thi câu lệnh trả về một giá trị duy nhất (ví dụ: COUNT, SUM, MAX).
        /// </summary>
        public static object ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            object result = null;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);

                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                result = command.ExecuteScalar();
            }
            return result;
        }
    }
}
