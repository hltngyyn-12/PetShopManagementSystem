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
using System.Drawing.Printing;

namespace PresentationLayer
{
    public partial class CashForm : Form
    {
        private string name;
        private BillBL billBL;
        private PrintDocument printDocument = new PrintDocument();
        private string printContent = "";

        public CashForm(string name)
        {
            InitializeComponent();
            this.name = name;
            billBL = new BillBL();
            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);
        }
        private void load_bill()
        {
            dgvCash.AutoGenerateColumns = false;
            dgvCash.DataSource = billBL.GetBill();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddBillForm addBillForm = new AddBillForm(name);
            addBillForm.ShowDialog();
            if (addBillForm.DialogResult == DialogResult.OK)
            {
                load_bill();
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font font = new Font("Times New Roman", 14);
            e.Graphics.DrawString(printContent, font, Brushes.Black, 100, 100);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvCash.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow selectedRow = dgvCash.CurrentRow;

            string cashId = selectedRow.Cells[0].Value.ToString();           // CashId
            string customer = selectedRow.Cells[1].Value.ToString();         // Customer Name
            string cashier = selectedRow.Cells[2].Value.ToString();          // Cashier
            string product = selectedRow.Cells[3].Value.ToString();          // Name Product
            string qty = selectedRow.Cells[4].Value.ToString();              // Qty
            string price = selectedRow.Cells[5].Value.ToString();            // Price
            string total = selectedRow.Cells[6].Value.ToString();            // Total

            printContent =
                "----- HÓA ĐƠN -----\n" +
                $"Mã hóa đơn: {cashId}\n" +
                $"Khách hàng: {customer}\n" +
                $"Thu ngân: {cashier}\n" +
                $"Sản phẩm: {product}\n" +
                $"Số lượng: {qty}\n" +
                $"Đơn giá: {price} VNĐ\n" +
                $"Tổng cộng: {total} VNĐ\n" +
                "-------------------";

            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = printDocument;

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDocument.Print();
            }
        }

        private void CashForm_Load(object sender, EventArgs e)
        {
            load_bill();
        }
    }
}
