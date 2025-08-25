using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransferObject
{
    public class Users
    {
        public int id { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string phone { get; set; }
        public string role { get; set; }
        public string dob { get; set; }
        public string password { get; set; }
        public Users(int id, string name, string address, string phone, string role, string dob, string password)
        {
            this.id = id;
            this.name = name;
            this.address = address;
            this.phone = phone;
            this.role = role;
            this.dob = dob;
            this.password = password;
        }
        public Users(string name, string address, string phone, string role, string dob, string password)
        {
            this.name = name;
            this.address = address;
            this.phone = phone;
            this.role = role;
            this.dob = dob;
            this.password = password;
        }
    }
}
