using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhanLop.UI.StatisticUI
{
    public partial class StatisticFRM : Form
    {
        
        public StatisticFRM()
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

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void StatisticFRM_Load(object sender, EventArgs e)
        {
            btnIncomeStatistic_Click(sender, e);
        }

        private void btnExpenseStatistic_Click(object sender, EventArgs e)
        {
            loadUserControl(contentPanel, new ExpenseStatisticUC());
        }

        private void btnIncomeStatistic_Click(object sender, EventArgs e)
        {
            loadUserControl(contentPanel, new IncomeStatisticUC());
        }

        private void btnTourStatistic_Click(object sender, EventArgs e)
        {
            loadUserControl(contentPanel, new TourStatisticUC());
        }

        private void btnTourGuideStatistic_Click(object sender, EventArgs e)
        {
            loadUserControl(contentPanel, new TourGuideStatisticUC());
        }

        private void loadUserControl(Panel panel, Control control)
        {
            panel.Controls.Clear();
            panel.Controls.Add(control);
        }
    }
}