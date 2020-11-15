using PhanLop.UI.CustomerUI;
using PhanLop.UI.ExpenseUI;
using PhanLop.UI.GroupInclusiveTourUI;
using PhanLop.UI.StatisticUI;
using PhanLop.UI.TourGuideUI;
using PhanLop.UI.TourUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhanLop.UI
{
    public partial class MainFRM : Form
    {
        
        public MainFRM()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btnTourFRM_Click(object sender, EventArgs e)
        {
            TourFRM tourFRM = new TourFRM();
            tourFRM.Show();
            tourFRM.Closed += formClosed;
            this.Hide();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            CustomerFRM customerrFRM = new CustomerFRM();
            customerrFRM.Show();
            customerrFRM.Closed += formClosed;
            this.Hide();
        }

        private void btnGITFRM_Click(object sender, EventArgs e)
        {
            GroupInclusiveTourFRM gitFRM = new GroupInclusiveTourFRM();
            gitFRM.Show();
            gitFRM.Closed += formClosed;
            this.Hide();
        }

        private void btnTourGuideFRM_Click(object sender, EventArgs e)
        {
            TourGuideFRM tourGuideFRM = new TourGuideFRM();
            tourGuideFRM.Show();
            tourGuideFRM.Closed += formClosed;
            this.Hide();
        }

        private void btnExpenseFRM_Click(object sender, EventArgs e)
        {
            ExpenseFRM expenseFRM = new ExpenseFRM();
            expenseFRM.Show();
            expenseFRM.Closed += formClosed;
            this.Hide();
        }

        private void btnStatistic_Click(object sender, EventArgs e)
        {
            StatisticFRM statisticFRM = new StatisticFRM();
            statisticFRM.Show();
            statisticFRM.Closed += formClosed;
            this.Hide();
        }

        private void formClosed(object sender, EventArgs e)
        {
            this.Show();
        }

    }
}