using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericSQLEncryptor
{
    class BasicSqlConnection
    {
        private readonly string SQLConnectionString = @"CONNECTION";

        public BasicSqlConnection(string connectionString)
        {
            SQLConnectionString = connectionString;
        }

        public void ConnectAsync()
        {
            using (SqlConnection sql = new SqlConnection(SQLConnectionString))
            {
                sql.
            }
        }

    }
}
