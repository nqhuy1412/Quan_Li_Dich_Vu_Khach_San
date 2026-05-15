using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace UngDungQLKS
{
    class Modify
    {
        public List<TaiKhoan> DsTaiKhoan(string query)
        {
            List<TaiKhoan> dstk = new List<TaiKhoan>();

            using (SqlConnection conn = ConnSQL.GetSqlConnection())
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string ma = reader["MaUser"].ToString();
                        string ten = reader["TenDangNhap"].ToString();
                        string mk = reader["MatKhau"].ToString();
                        string macv = reader["MaCV"].ToString();

                        dstk.Add(new TaiKhoan(ma, ten, mk, macv));
                    }
                }
            }

            return dstk;
        }
    }
}
