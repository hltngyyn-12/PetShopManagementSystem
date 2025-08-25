using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransferObject
{
    public class Bill
    {
        public int id {  get; set; }
        public string customerName { get; set; }
        public string cashierName { get; set; }
        public string name { get; set; }
        public int qty { get; set; }
        public decimal price { get; set; }
        public decimal total { get; set; }
        public Bill(int id, string customerName, string cashierName, string name, int qty, decimal price, decimal total)
        {
            this.id = id;
            this.customerName = customerName;
            this.cashierName = cashierName;
            this.name = name;
            this.qty = qty;
            this.price = price;
            this.total = total;
        }
        public Bill(string customerName, string cashierName, string name, int qty, decimal price, decimal total)
        {
            this.customerName = customerName;
            this.cashierName = cashierName;
            this.name = name;
            this.qty = qty;
            this.price = price;
            this.total = total;
        }
    }
}
