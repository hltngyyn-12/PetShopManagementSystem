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
    public class LoginBL
    {
        private LoginDL loginDL;
        public LoginBL()
        {
            loginDL = new LoginDL();
        }
        public List<string> CheckLogin(string username, string password)
        {
            List<string> result = new List<string>();
            try
            {
                return loginDL.CheckLogin(username, password);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
