using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using TransferObject;
using System.CodeDom;
using System.Diagnostics;

namespace DataLayer
{
    public class ProductDL : DataProvider
    {
        public int AddProduct(Products product)
        {
            string sql = "usp_AddProduct";
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@pname", product.name),
                new SqlParameter("@ptype", product.type),
                new SqlParameter("@pcategory", product.category),
                new SqlParameter("@pqty", product.qty),
                new SqlParameter("@pprice", product.price)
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
        public int UpdateProduct(Products product)
        {
            string sql = "usp_UpdateProduct";
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@pcode", product.code),
                new SqlParameter("@pname", product.name),
                new SqlParameter("@ptype", product.type),
                new SqlParameter("@pcategory", product.category),
                new SqlParameter("@pqty", product.qty),
                new SqlParameter("@pprice", product.price)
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
        public int DeleteProduct(int id)
        {
            string sql = "usp_DelProduct";
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@pcode", id),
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
        public List<Products> FindProducts(string Name)
        {
            string sql = "usp_FindProduct";
            string name, type, category;
            decimal price;
            int code, qty;
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@name", "%" + Name + "%"),
            };
            List<Products> products = new List<Products>();
            try
            {
                Connection();
                using (SqlDataReader reader = MyExcuteReader(sql, CommandType.StoredProcedure, parameters))
                {
                    while (reader.Read())
                    {
                        code = (int)reader["pcode"];
                        name = reader["pname"].ToString();
                        type = reader["ptype"].ToString();
                        category = reader["pcategory"].ToString();
                        qty = (int)reader["pqty"];
                        price = (decimal)reader["pprice"];
                        Products product = new Products(code, name, type, category, qty, price);
                        products.Add(product);
                    }
                    return products;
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
        public List<Products> GetProducts()
        {
            string sql = "SELECT * FROM tbProduct";
            string name, type, category;
            decimal price;
            int code, qty;
            List<Products> products = new List<Products>();
            try
            {
                Connection();
                using (SqlDataReader reader = MyExcuteReader(sql, CommandType.Text))
                {
                    while (reader.Read())
                    {
                        code = (int)reader["pcode"];
                        name = reader["pname"].ToString();
                        type = reader["ptype"].ToString();
                        category = reader["pcategory"].ToString();
                        qty = (int)reader["pqty"];
                        price = (decimal)reader["pprice"];
                        Products product = new Products(code, name, type, category, qty, price);
                        products.Add(product);
                    }
                    return products;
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
        public List<string> GetProductName()
        {
            string sql = "SELECT pname FROM tbProduct";
            string name;
            List<string> productNames = new List<string>();
            try
            {
                Connection();
                using (SqlDataReader reader = MyExcuteReader(sql, CommandType.Text))
                {
                    while (reader.Read())
                    {
                        name = reader["pname"].ToString();
                        productNames.Add(name);
                    }
                    return productNames;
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
        public string FindCategoryProduct(string Name)
        {
            string sql = "usp_FindCategoryProduct";
            string category;
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@name", Name),
            };
            try
            {
                Connection();
                using (SqlDataReader reader = MyExcuteReader(sql, CommandType.StoredProcedure, parameters))
                {
                    if (reader.Read())
                    {
                        category = reader["pcategory"].ToString();
                        return category;
                    }
                    else
                    {
                        return null;
                    }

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
        public decimal FindPriceProduct(string Name)
        {
            string sql = "usp_FindPriceProduct";
            decimal price;
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@name", Name),
            };
            try
            {
                Connection();
                using (SqlDataReader reader = MyExcuteReader(sql, CommandType.StoredProcedure, parameters))
                {
                    if (reader.Read())
                    {
                        price = (decimal)reader["pprice"];
                        return price;
                    }
                    else
                    {
                        return -1;
                    }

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
        public int MinusQuantity(int qty, string name)
        {
            string sql = "usp_MinusQuantity";
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@qty", qty),
                new SqlParameter("@name", name)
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
        public int GetQuantity(string name)
        {
            string sql = "usp_GetQuantity";
            int qty;
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@name", name)
            };
            try
            {
                Connection();
                using (SqlDataReader reader = MyExcuteReader(sql, CommandType.StoredProcedure, parameters))
                {
                    if (reader.Read())
                    {
                        qty = (int)reader["pqty"];
                        return qty;
                    }
                    else
                    {
                        return -1;
                    }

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
