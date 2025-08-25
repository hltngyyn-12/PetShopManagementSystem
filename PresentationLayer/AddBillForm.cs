using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TransferObject;
using BusinessLayer;
using System.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;
using System.Diagnostics;

namespace PresentationLayer
{
    public partial class AddBillForm: Form
    {
        private CustomerBL customerBL;
        private ProductBL productBL;
        private BillBL billBL;
        public AddBillForm(string cashierName)
        {
            InitializeComponent();
            lblCashier.Text = cashierName;
            customerBL = new CustomerBL();
            productBL = new ProductBL();
            billBL = new BillBL();
        }
        private void load_bill()
        {

        }

        private void AddBillForm_Load(object sender, EventArgs e)
        {
            cbCustomerName.DataSource = customerBL.GetCustomerName();
            cbProductName.DataSource = productBL.GetProductName();
        }

        private void cbProductName_SelectedIndexChanged(object sender, EventArgs e)
        {
            decimal price;
            price = productBL.FindPriceProduct(cbProductName.SelectedValue.ToString());
            lblPrice.Text = price.ToString();
            lblTotal.Text = price.ToString();
            txtQty.Text = "";
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            txtQty.KeyPress += txtQty_KeyPress;
            if (txtQty.Text.Length > 0)
            {
                int qty = Convert.ToInt32(txtQty.Text);
                lblTotal.Text = (decimal.Parse(lblPrice.Text) * qty).ToString();
            }
            else
            {
                lblTotal.Text = (productBL.FindPriceProduct(cbProductName.SelectedValue.ToString())).ToString();
            }
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnCash_Click(object sender, EventArgs e)
        {
            string customerName, cashierName, nameProduct;
            decimal price, total;
            int qty;
            if (txtQty.Text == "")
            {
                MessageBox.Show("Vui lòng nhập số lượng!");
                return;
            }
            customerName = cbCustomerName.Text;
            cashierName = lblCashier.Text;
            nameProduct = cbProductName.Text;
            qty = Convert.ToInt32(txtQty.Text);
            price = Convert.ToDecimal(lblPrice.Text);
            total = Convert.ToDecimal(lblTotal.Text);
            Bill bill = new Bill(customerName, cashierName, nameProduct, qty, price, total);
            try
            {
                int qtyReal = productBL.GetQuantity(nameProduct);
                if (qtyReal < qty)
                {
                    MessageBox.Show("Số lượng sản phẩm không đủ!");
                    return;
                }
                billBL.SaveBill(bill);
                productBL.MinusQuantity(qtyReal - qty, nameProduct);
                MessageBox.Show("Tổng số tiền cần thanh toán là: " + lblTotal.Text);
                MessageBox.Show("Thanh toán thành công !");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thanh toán\n" + ex.Message);
            }
        }
    }
}
