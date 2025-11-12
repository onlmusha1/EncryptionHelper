using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using EncryptionManager;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericSQLEncryptor
{
    class SqlEncryptor
    {
        private readonly string ConnectionString = @"Connection";
        private readonly string TableName = "";
        private readonly string ColumnName = "";


        public SqlEncryptor(string connectionString, string tableName, string columnName)
        {
            ConnectionString = connectionString;
            TableName = tableName;
            ColumnName = columnName;
        }

        public void ConnectEncryptEnd(string Key, string IV)
        {
            List<object> sqlData = new List<object>();
            using (SqlConnection sql = new SqlConnection(ConnectionString))
            {

                sql.Open();
                SqlCommand cmd = sql.CreateCommand();
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.ExecuteNonQuery();
                cmd.CommandText = ("SELECT '" + ColumnName + "' FROM '" + TableName + "'");

                
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if(reader.HasRows)
                    {
                        while(reader.Read())
                        { 
                            sqlData.Add(reader.GetValue(0));
                        }
                    }
                }
                EncryptionService encrypt = new EncryptionService(Key, IV, ValidBlockSizes.bit256);
                string sqlQuery = "Update '" + TableName + "' SET";
                foreach (object obj in sqlData)
                {
                    encrypt.EncryptObj(obj);
                }

                SqlCommand update = sql.CreateCommand();
                update.CommandType = System.Data.CommandType.Text;
                update.ExecuteNonQuery();


                cmd.CommandText = ("UPDATE '" + TableName + "'");
            }
            

           

        }

    }
}
