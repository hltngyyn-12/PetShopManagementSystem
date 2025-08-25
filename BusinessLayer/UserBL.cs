using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using TransferObject;
using DataLayer;

namespace BusinessLayer
{
    public class UserBL
    {
        private UserDL userDL;
        public UserBL()
        {
            userDL = new UserDL();
        }
        public int AddUser(Users user)
        {
            try
            {
                return userDL.AddUser(user);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int UpdateUser(Users user)
        {
            try
            {
                return userDL.UpdateUser(user);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int DeleteUser(int id)
        {
            try
            {
                return userDL.DeleteUser(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<Users> FindUsers(string name)
        {
            try
            {
                return userDL.FindUsers(name);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<Users> GetUsers()
        {
            try
            {
                return userDL.GetUsers();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
