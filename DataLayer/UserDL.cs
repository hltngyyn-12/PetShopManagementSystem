using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using TransferObject;

namespace DataLayer
{
    public class UserDL : DataProvider
    {
        public int AddUser(Users user)
        {
            string sql = "usp_AddUser";
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@name", user.name),
                new SqlParameter("@address", user.address),
                new SqlParameter("@phone", user.phone),
                new SqlParameter("@role", user.role),
                new SqlParameter("@dob", Convert.ToDateTime(user.dob)),
                new SqlParameter("@password", user.password)
            };
            try
            {
                return MyExcuteNonQuerry(sql, CommandType.StoredProcedure, parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int UpdateUser(Users user)
        {
            string sql = "usp_UpdateUser";
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@id", user.id),
                new SqlParameter("@name", user.name),
                new SqlParameter("@address", user.address),
                new SqlParameter("@phone", user.phone),
                new SqlParameter("@role", user.role),
                new SqlParameter("@dob", Convert.ToDateTime(user.dob)),
                new SqlParameter("@password", user.password)
            };
            try
            {
                return MyExcuteNonQuerry(sql, CommandType.StoredProcedure, parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int DeleteUser(int id)
        {
            string sql = "usp_DelUser";
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@id", id),
            };
            try
            {
                return MyExcuteNonQuerry(sql, CommandType.StoredProcedure, parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<Users> FindUsers(string Name)
        {
            string sql = "usp_FindUser";
            string name, address, phone, role, password, dob;
            int id;
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@name", "%" + Name + "%"),
            };
            List<Users> users = new List<Users>();
            try
            {
                Connection();
                using (SqlDataReader reader = MyExcuteReader(sql, CommandType.StoredProcedure, parameters))
                {
                    while (reader.Read())
                    {
                        id = (int)reader["id"];
                        name = reader["name"].ToString();
                        address = reader["address"].ToString();
                        phone = reader["phone"].ToString();
                        role = reader["role"].ToString();
                        dob = reader["dob"].ToString();
                        password = reader["password"].ToString();
                        Users user = new Users(id, name, address, phone, role, dob, password);
                        users.Add(user);
                    }
                    return users;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                Disconnection();
            }
        }
        public List<Users> GetUsers()
        {
            string sql = "SELECT * FROM tbUser";
            string name, address, phone, role, password, dob;
            int id;
            List<Users> users = new List<Users>();
            try
            {
                Connection();
                using (SqlDataReader reader = MyExcuteReader(sql, CommandType.Text))
                {
                    while (reader.Read())
                    {
                        id = (int)reader["id"];
                        name = reader["name"].ToString();
                        address = reader["address"].ToString();
                        phone = reader["phone"].ToString();
                        role = reader["role"].ToString();
                        dob = reader["dob"].ToString();
                        password = reader["password"].ToString();
                        Users user = new Users(id, name, address, phone, role, dob, password);
                        users.Add(user);
                    }
                    return users;
                }
            }
            catch (Exception ex)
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
