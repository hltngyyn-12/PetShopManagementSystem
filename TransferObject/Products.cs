using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransferObject
{
    public class Products
    {
        public int code {  get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string category { get; set; }
        public int qty { get; set; }
        public decimal price { get; set; }
        public Products(int code, string name, string type, string category, int qty, decimal price)
        {
            this.code = code;
            this.name = name;
            this.type = type;
            this.category = category;
            this.qty = qty;
            this.price = price;
        }
        public Products(string name, string type, string category, int qty, decimal price)
        {
            this.name = name;
            this.type = type;
            this.category = category;
            this.qty = qty;
            this.price = price;
        }
    }
}
