using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace UngDungQLKS
{
    class ConnSQL
    {
        private static string strconn = @"Data Source=DESKTOP-TNCJ88D\SQLEXPRESS;Initial Catalog=QLKS;Persist Security Info=True;User ID=sa;Password=***********";
        public static SqlConnection GetSqlConnection()
        {
            return new SqlConnection(strconn);
        }
    }
}
