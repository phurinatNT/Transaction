using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Transaction
{
    internal class DBConnect
    {
        public static string ConnectionString => "Data Source=ADM403-24\\SQLEXPRESS; Initial Catalog=Company_DB; Integrated Security=SSPI; TrustServerCertificate=true";

        public static SqlConnection Company_DB_Connect()
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}
