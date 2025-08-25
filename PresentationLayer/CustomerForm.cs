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
    public partial class CustomerForm : Form
    {
        private CustomerBL customerBL;
        public CustomerForm()
        {
            InitializeComponent();
            customerBL = new CustomerBL();
        }
        public void Load_Customer()
        {
            dgvCustomer.AutoGenerateColumns = false;
            dgvCustomer.DataSource = customerBL.GetCustomers();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            CustomerModule module = new CustomerModule(-1);
            module.btnUpdate.Visible = false;
            module.btnSave.Visible = true;
            if (module.ShowDialog() == DialogResult.OK)
            {
                Load_Customer();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string name = txtSearch.Text;
            if (name == "")
            {
                dgvCustomer.AutoGenerateColumns = false;
                dgvCustomer.DataSource = null;
            }
            else
            {
                dgvCustomer.AutoGenerateColumns = false;
                dgvCustomer.DataSource = customerBL.FindCustomers(name);
            }
        }

        private void dgvCustomer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int id;
            string colName = dgvCustomer.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {
                
                id = (int)dgvCustomer.Rows[e.RowIndex].Cells[0].Value;
                CustomerModule module = new CustomerModule(id);
                module.btnSave.Visible = false;
                module.btnUpdate.Visible = true;
                module.txtName.Text = dgvCustomer.Rows[e.RowIndex].Cells[1].Value.ToString();
                module.txtAddress.Text = dgvCustomer.Rows[e.RowIndex].Cells[2].Value.ToString();
                module.txtPhone.Text = dgvCustomer.Rows[e.RowIndex].Cells[3].Value.ToString();
                module.ShowDialog();
                if (module.DialogResult == DialogResult.OK)
                {
                    Load_Customer();
                }
            }
            if (colName == "Delete")
            {
                id = (int)dgvCustomer.Rows[e.RowIndex].Cells[0].Value;
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa khách hàng này không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        if (customerBL.DeleteCustomer(id) > 0)
                        {
                            MessageBox.Show("Xóa khách hàng thành công!");
                        }
                        else
                        {
                            MessageBox.Show("Xóa khách hàng thất bại!");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xóa khách hàng!\n" + ex.Message);
                    }
                    finally
                    {
                        Load_Customer();
                    }
                }
            }
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            Load_Customer();
        }
    }
}
