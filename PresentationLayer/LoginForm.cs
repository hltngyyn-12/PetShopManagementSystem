using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayer;
using TransferObject;
using System.Data.SqlClient;
using System.Web.Security;
using System.Xml.Linq;
using iTextSharp.xmp.impl;

namespace PresentationLayer
{
    public partial class LoginForm : Form
    {
        private LoginBL loginBL;
        public LoginForm()
        {
            InitializeComponent();
            loginBL = new LoginBL();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Đóng ứng dụng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtname.Text == "" || txtpass.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string username = txtname.Text;
            string password = txtpass.Text;
            try
            {
                List<string> result = loginBL.CheckLogin(username, password);
                if (result.Count > 0)
                {
                    string name = result[0];
                    string role = result[1];
                    MessageBox.Show("Welcome  " + name + " |", "ACCESS GRANTED", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MainForm mainForm = new MainForm();
                    if (role == "Administrator")
                    {
                        mainForm.btnUser.Enabled = true;
                    }
                    mainForm.Show();
                    mainForm.lblUsername.Text = name;
                    mainForm.lblRole.Text = role;
                    mainForm.cashierName = name;
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến cơ sở dữ liệu\n " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        }

        private void btnForget_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hãy liên lạc với Admin!", "Quên mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
