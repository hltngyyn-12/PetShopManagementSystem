using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer
{
    public partial class MainForm : Form
    {
        public string cashierName { get; set; }
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void openForm(Form form)
        {
            form.TopLevel = false;
            panelChild.Controls.Clear();
            panelChild.Controls.Add(form);
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            openForm(new Dashboard());
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            openForm(new CustomerForm());
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            openForm(new UserForm());
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            openForm(new ProductForm());
        }

        private void btnCash_Click_1(object sender, EventArgs e)
        {
            openForm(new CashForm(cashierName));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Đăng xuất?", "Xác Nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                this.Dispose();
                login.ShowDialog();
            }
        }
    }
}
