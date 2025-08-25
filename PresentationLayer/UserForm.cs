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
    public partial class UserForm : Form
    {
        private UserBL userBL;
        public UserForm()
        {
            InitializeComponent();
            userBL = new UserBL();
        }
        public void Load_User()
        {
            txtSearch.Text = "";
            dgvUser.AutoGenerateColumns = false;
            dgvUser.DataSource = userBL.GetUsers(); 
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            UserModule userModule = new UserModule(-1);
            userModule.btnUpdate.Visible = false;
            userModule.btnSave.Visible = true;
            userModule.ShowDialog();
            if (userModule.DialogResult == DialogResult.OK)
            {
                Load_User();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string name = txtSearch.Text;
            if (name == "")
            {
                dgvUser.AutoGenerateColumns = false;
                dgvUser.DataSource = null;
            }
            else
            {
                dgvUser.AutoGenerateColumns = false;
                dgvUser.DataSource = userBL.FindUsers(name);
            }
        }

        private void dgvUser_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            int id;
            string colName = dgvUser.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {

                id = (int)dgvUser.Rows[e.RowIndex].Cells[0].Value;
                UserModule module = new UserModule(id);
                module.btnSave.Visible = false;
                module.btnUpdate.Visible = true;
                module.txtName.Text = dgvUser.Rows[e.RowIndex].Cells[1].Value.ToString();
                module.txtAddress.Text = dgvUser.Rows[e.RowIndex].Cells[2].Value.ToString();
                module.txtPhone.Text = dgvUser.Rows[e.RowIndex].Cells[3].Value.ToString();
                module.cbRole.Text = dgvUser.Rows[e.RowIndex].Cells[4].Value.ToString();
                module.dtDob.Value = Convert.ToDateTime(dgvUser.Rows[e.RowIndex].Cells[5].Value);
                module.txtPass.Text = dgvUser.Rows[e.RowIndex].Cells[6].Value.ToString();
                module.ShowDialog();
                if (module.DialogResult == DialogResult.OK)
                {
                    Load_User();
                }
            }
            if (colName == "Delete")
            {
                id = (int)dgvUser.Rows[e.RowIndex].Cells[0].Value;
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa người dùng này không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        if (userBL.DeleteUser(id) > 0)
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
                        Load_User();
                    }
                }
            }
        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            Load_User();
        }
    }
}
