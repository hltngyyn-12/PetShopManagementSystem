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
    public partial class UserModule : Form
    {
        private int id;
        private UserBL userBL;
        public UserModule(int id)
        {
            InitializeComponent();
            userBL = new UserBL();
            this.id = id;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name, address, phone, role, password, dob;
            if (txtName.Text == "" || txtAddress.Text == "" || txtPhone.Text == "" || cbRole.SelectedIndex == -1 ||
                (cbRole.Text != "Employee" && txtPass.Text == ""))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            if (!CheckAge()) return;
            name = txtName.Text;
            address = txtAddress.Text;
            phone = txtPhone.Text;
            role = cbRole.Text;
            dob = dtDob.Text;
            password = txtPass.Text;
            Users user = new Users(name, address, phone, role, dob, password);
            try
            {
                userBL.AddUser(user);
                MessageBox.Show("Thêm user thành công!");
                this.DialogResult = DialogResult.OK;
                this.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thêm user thất bại!\n" + ex.Message);
            }
            finally
            {
                txtName.Text = "";
                txtAddress.Text = "";
                txtPhone.Text = "";
                cbRole.SelectedIndex = -1;
                txtPass.Text = "";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            string name, address, phone, role, password, dob;
            if (txtName.Text == "" || txtAddress.Text == "" || txtPhone.Text == "" || cbRole.SelectedIndex == -1 ||
                (cbRole.Text != "Employee" && txtPass.Text == ""))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin !");
                return;
            }
            if (!CheckAge()) return;
            name = txtName.Text;
            address = txtAddress.Text;
            phone = txtPhone.Text;
            role = cbRole.Text;
            dob = dtDob.Text;
            password = txtPass.Text;
            Users user = new Users(id, name, address, phone, role, dob, password);
            try
            {
                userBL.UpdateUser(user);
                MessageBox.Show("Cập nhật user thành công !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cập nhật user thất bại!\n" + ex.Message);
            }
            finally
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void cbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbRole.Text == "Employee")
            {
                this.Height = 453 - 26;
                lblPass.Visible = false;
                txtPass.Visible = false;
            }
            else
            {
                lblPass.Visible = true;
                txtPass.Visible = true;
                this.Height = 453;
            }
        }

        private bool CheckAge()
        {
            if (checkAGe(dtDob.Value) < 18)
            {
                MessageBox.Show("Người dùng chưa đủ 18 tuổi!", "Cảnh báo");
                return false;
            }
            return true;
        }

        private static int checkAGe(DateTime dateofBirth)
        {
            int age = DateTime.Now.Year - dateofBirth.Year;
            if (DateTime.Now.DayOfYear < dateofBirth.DayOfYear)
                age--;
            return age;
        }
    }
}
