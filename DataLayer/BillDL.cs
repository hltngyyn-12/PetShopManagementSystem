using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransferObject;
using System.Data;
using System.Data.SqlClient;

namespace DataLayer
{
    public class BillDL : DataProvider
    {
        public List<Bill> GetBill()
        {
            string sql = "SELECT * FROM tbCash";
            string cname, cashier, nameProduct;
            int id, qty;
            decimal price, total;
            List<Bill> bills = new List<Bill>();
            try
            {
                Connection();
                using (SqlDataReader reader = MyExcuteReader(sql, CommandType.Text))
                {
                    while (reader.Read())
                    {
                        id = (int)reader["cashid"];
                        cname = reader["cname"].ToString();
                        cashier = reader["cashier"].ToString();
                        nameProduct = reader["name"].ToString();
                        qty = (int)reader["qty"];
                        price = (decimal)reader["price"];
                        total = (decimal)reader["total"];
                        Bill bill = new Bill(id, cname, cashier, nameProduct, qty, price, total);
                        bills.Add(bill);
                    }
                    return bills;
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
        public int SaveBill(Bill bill)
        {
            string sql = "usp_SaveCash";
            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@name", bill.name),
                new SqlParameter("@qty", bill.qty),
                new SqlParameter("@price", bill.price),
                new SqlParameter("@total", bill.total),
                new SqlParameter("@cname", bill.customerName),
                new SqlParameter("@cashier", bill.cashierName)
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
    }
}
