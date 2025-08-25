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
    public partial class Dashboard : Form
    {
        private DashBoardBL dashBoardBL;
        public Dashboard()
        {
            InitializeComponent();
            dashBoardBL = new DashBoardBL();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            lblDog.Text = dashBoardBL.extractData("Dog").ToString();
            lblCat.Text = dashBoardBL.extractData("Cat").ToString();
            lblbird.Text = dashBoardBL.extractData("Bird").ToString();
            lblFish.Text = dashBoardBL.extractData("Fish").ToString();
        }
    }
}
