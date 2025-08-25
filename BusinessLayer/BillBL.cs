using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransferObject;
using System.Data;
using System.Data.SqlClient;
using DataLayer;
using System.Security.Cryptography;

namespace BusinessLayer
{
    public class BillBL
    {
        private BillDL billDL;
        public BillBL()
        {
            billDL = new BillDL();
        }
        public List<Bill> GetBill()
        {
            try
            {
                return billDL.GetBill();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int SaveBill(Bill bill)
        {
            try
            {
                return billDL.SaveBill(bill);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
