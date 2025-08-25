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
    public class CustomerDL : DataProvider
    {
        public int AddCustomer(Customers customer)
        {
            string sql = "usp_AddCustomer";
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@name", customer.name),
                new SqlParameter("@address", customer.address),
                new SqlParameter("@phone", customer.phone)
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
        public int UpdateCustomer(Customers customer)
        {
            string sql = "usp_UpdateCustomer";
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@id", customer.id),
                new SqlParameter("@name", customer.name),
                new SqlParameter("@address", customer.address),
                new SqlParameter("@phone", customer.phone)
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
        public int DeleteCustomer(int id)
        {
            string sql = "usp_DelCustomer";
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
        public List<Customers> FindCustomers(string Name)
        {
            string sql = "usp_FindCustomer";
            string name, address, phone;
            int id;
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@name", "%" + Name + "%"),
            };
            List<Customers> customers = new List<Customers>();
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
                        Customers customer = new Customers(id, name, address, phone);
                        customers.Add(customer);
                    }
                    return customers;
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
        public List<Customers> GetCustomers()
        {
            string sql = "SELECT * FROM tbCustomer";
            string name, address, phone;
            int id;
            List<Customers> customers = new List<Customers>();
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
                        Customers customer = new Customers(id, name, address, phone);
                        customers.Add(customer);
                    }
                    return customers;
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
        public List<string> GetCustomerName()
        {
            string sql = "SELECT name FROM tbCustomer";
            string name;
            List<string> customerNames = new List<string>();
            try
            {
                Connection();
                using (SqlDataReader reader = MyExcuteReader(sql, CommandType.Text))
                {
                    while (reader.Read())
                    {
                        name = reader["name"].ToString();
                        customerNames.Add(name);
                    }
                    return customerNames;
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
