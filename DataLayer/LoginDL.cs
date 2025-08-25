using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using TransferObject;

namespace DataLayer
{
    public class LoginDL : DataProvider
    {
        public List<string> CheckLogin(string username, string password)
        {
            string sql = "SELECT name, role FROM tbUser WHERE name=@name AND password=@password";
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@name", username),
                new SqlParameter("@password", password)
            };
            List<string> result = new List<string>();
            try
            {
                Connection();
                using (SqlDataReader reader = MyExcuteReader(sql, CommandType.Text, parameters))
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            result.Add(reader["name"].ToString());
                            result.Add(reader["role"].ToString());
                        }
                    }

                }
                return result;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                Disconnection();
            }
        }
        
    }
}
