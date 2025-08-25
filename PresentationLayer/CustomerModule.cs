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

namespace PresentationLayer
{
    public partial class CustomerModule : Form
    {
        private CustomerBL customerBL;
        private int id;
        public CustomerModule(int id)
        {
            InitializeComponent();
            customerBL = new CustomerBL();
            this.id = id;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name, address, phone;
            if (txtName.Text == "" || txtAddress.Text == "" || txtPhone.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            name = txtName.Text;
            address = txtAddress.Text;
            phone = txtPhone.Text;
            Customers customer = new Customers(name, address, phone);
            try
            {
                customerBL.AddCustomer(customer);
                MessageBox.Show("Thêm khách hàng thành công!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thêm khách hàng thất bại!\n" + ex.Message);
            }
            finally
            {
                txtName.Text = "";
                txtAddress.Text = "";
                txtPhone.Text = "";
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string name, address, phone;
            if (txtName.Text == "" || txtAddress.Text == "" || txtPhone.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            name = txtName.Text;
            address = txtAddress.Text;
            phone = txtPhone.Text;
            Customers customer = new Customers(id, name, address, phone);
            try
            {
                if (customerBL.UpdateCustomer(customer) > 0)
                {
                    MessageBox.Show("Cập nhật khách hàng thành công!");
                    return;
                }
                else
                {
                    MessageBox.Show("Cập nhật khách hàng thất bại!");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật khách hàng!\n" + ex.Message);
            }
            finally
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
