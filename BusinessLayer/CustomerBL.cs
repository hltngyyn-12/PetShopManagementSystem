using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using TransferObject;
using DataLayer;

namespace BusinessLayer
{
    public class CustomerBL
    {
        private CustomerDL customerDL;
        public CustomerBL()
        {
            customerDL = new CustomerDL();
        }
        public int AddCustomer(Customers customer)
        {
            try
            {
                return customerDL.AddCustomer(customer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int UpdateCustomer(Customers customer)
        {
            try
            {
                return customerDL.UpdateCustomer(customer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int DeleteCustomer(int id)
        {
            try
            {
                return customerDL.DeleteCustomer(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<Customers> FindCustomers(string name)
        {
            try
            {
                return customerDL.FindCustomers(name);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<Customers> GetCustomers()
        {
            try
            {
                return customerDL.GetCustomers();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<string> GetCustomerName()
        {
            try
            {
                return customerDL.GetCustomerName();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
