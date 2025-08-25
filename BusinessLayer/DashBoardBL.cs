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
    public class DashBoardBL
    {
        private DashBoardDL dashBoardDL;
        public DashBoardBL()
        {
            dashBoardDL = new DashBoardDL();
        }
        public int extractData(string str)
        {
            try
            {
                return dashBoardDL.extractData(str);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
