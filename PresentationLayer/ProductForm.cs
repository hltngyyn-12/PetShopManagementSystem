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
    public partial class ProductForm : Form
    {
        private ProductBL productBL;
        public ProductForm()
        {
            InitializeComponent();
            productBL = new ProductBL();
        }

        public void Load_Product()
        {
            txtSearch.Text = "";
            dgvProduct.AutoGenerateColumns = false;
            dgvProduct.DataSource = productBL.GetProducts();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ProductModule productModule = new ProductModule(-1);
            productModule.btnUpdate.Visible = false;
            productModule.btnSave.Visible = true;
            if (productModule.ShowDialog() == DialogResult.OK)
            {
                Load_Product();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string name = txtSearch.Text;
            if (name == "")
            {
                dgvProduct.AutoGenerateColumns = false;
                dgvProduct.DataSource = null;
            }
            else
            {
                dgvProduct.AutoGenerateColumns = false;
                dgvProduct.DataSource = productBL.FindProducts(name);
            }
        }

        private void dgvProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int id;
            string colName = dgvProduct.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {

                id = (int)dgvProduct.Rows[e.RowIndex].Cells[0].Value;
                ProductModule module = new ProductModule(id);
                module.btnSave.Visible = false;
                module.btnUpdate.Visible = true;
                module.txtName.Text = dgvProduct.Rows[e.RowIndex].Cells[1].Value.ToString();
                module.txttype.Text = dgvProduct.Rows[e.RowIndex].Cells[2].Value.ToString();
                module.cbCategory.Text = dgvProduct.Rows[e.RowIndex].Cells[3].Value.ToString();
                module.txtQty.Text = dgvProduct.Rows[e.RowIndex].Cells[4].Value.ToString();
                module.txtPrice.Text = dgvProduct.Rows[e.RowIndex].Cells[5].Value.ToString();
                module.ShowDialog();
                if (module.DialogResult == DialogResult.OK)
                {
                    Load_Product();
                }
            }
            if (colName == "Delete")
            {
                id = (int)dgvProduct.Rows[e.RowIndex].Cells[0].Value;
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa sản phẩm này không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        if (productBL.DeleteProduct(id) > 0)
                        {
                            MessageBox.Show("Xóa sản phẩm thành công!");
                        }
                        else
                        {
                            MessageBox.Show("Xóa sản phẩm thất bại!");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xóa sản phẩm!\n" + ex.Message);
                    }
                    finally
                    {
                        Load_Product();
                    }
                }
            }
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            Load_Product();
        }
    }
}
