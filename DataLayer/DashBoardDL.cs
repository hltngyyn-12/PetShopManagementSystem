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
    public class DashBoardDL : DataProvider
    {
        public int extractData(string str)
        {
            string sql = "SELECT ISNULL(SUM(pqty),0) AS qty FROM tbProduct WHERE pcategory='" + str + "'";
            try
            {
                return (int)MyExcuteScalar(sql, CommandType.Text);
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }


    }
}
