using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using TransferObject;
using BusinessLayer;
using System.Net;
using System.Web.Security;

namespace PresentationLayer
{
    public partial class ProductModule : Form
    {
        private int id;
        private ProductBL productBL;
        public ProductModule(int id)
        {
            InitializeComponent();
            this.id = id;
            productBL = new ProductBL();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name, type, category;
            int qty;
            decimal price;
            if (txtName.Text == "" || txtPrice.Text == "" || txtQty.Text == "" || cbCategory.SelectedIndex == -1 || txttype.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            name = txtName.Text;
            type = txttype.Text;
            category = cbCategory.Text;
            qty = int.Parse(txtQty.Text);
            price = decimal.Parse(txtPrice.Text);
            Products product = new Products(name, type, category, qty, price);
            try
            {
                productBL.AddProduct(product);
                MessageBox.Show("Thêm sản phẩm thành công!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thêm sản phẩm thất bại!\n" + ex.Message);
            }
            finally
            {
                txtName.Text = "";
                txtPrice.Text = "";
                txtQty.Text = "";
                cbCategory.SelectedIndex = -1;
                txttype.Text = "";
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string name, type, category;
            int qty;
            decimal price;
            if (txtName.Text == "" || txtPrice.Text == "" || txtQty.Text == "" || cbCategory.SelectedIndex == -1 || txttype.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            name = txtName.Text;
            type = txttype.Text;
            category = cbCategory.Text;
            qty = int.Parse(txtQty.Text);
            price = decimal.Parse(txtPrice.Text);
            Products product = new Products(id, name, type, category, qty, price);
            try
            {
                productBL.UpdateProduct(product);
                MessageBox.Show("Cập nhật sản phẩm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cập nhật sản phẩm thất bại!\n" + ex.Message);
            }
            finally
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }


        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }
    }
}
