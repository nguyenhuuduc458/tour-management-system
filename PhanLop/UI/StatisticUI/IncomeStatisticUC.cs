using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS.Services;
using DTO.Models.Statistical;

namespace PhanLop.UI.StatisticUI
{
    public partial class IncomeStatisticUC : UserControl
    {
        StatisticalServices service = StatisticalServices.getInstance();
        List<IncomeStatistical> listICOrigin = new List<IncomeStatistical>();
        List<IncomeDetailModel> listICDetail = new List<IncomeDetailModel>();

        public IncomeStatisticUC()
        {
            InitializeComponent();
        }

        private void IncomeStatisticUC_Load(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);   // get the first day of the current month
            var endDate = startDate.AddMonths(1).AddDays(-1);       // get the last day of the current month

            dtpFrom.Value = startDate;
            dtpTo.Value = endDate;

            btnStatistic_Click(sender, e);
        }

        private void txtSearchTourIncome_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearchTourIncome.Text;
            if(!string.IsNullOrEmpty(search))
            {
                List<IncomeStatistical> listForSearch = listICOrigin;
                bdsIncome.DataSource = listForSearch.Where(x => x.TourName.ToUpper().Contains(search.ToUpper()));
                dtgGITIncome.Refresh();
            }
            else
            {
                bdsIncome.DataSource = listICOrigin;
                dtgGITIncome.Refresh();
            }
        }

        private void txtSearchGITIncome_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearchGITIncome.Text;
            if(!string.IsNullOrEmpty(search))
            {
                List<IncomeDetailModel> listForSearch = listICDetail;
                incomeDetailModelBindingSource.DataSource = listForSearch.Where(x => x.GITName.ToUpper().Contains(search.ToUpper()));
                dtgGITIncome.Refresh();
            }
            else
            {
                incomeDetailModelBindingSource.DataSource = listICDetail;
                dtgGITIncome.Refresh();
            }
        }

        private void dtgTourIncome_CurrentCellChanged(object sender, EventArgs e)
        {
            DateTime start = DateTime.ParseExact(dtpFrom.Text, "dd-MM-yyyy", null);
            DateTime end = DateTime.ParseExact(dtpTo.Text, "dd-MM-yyyy", null);
            IncomeStatistical ic = bdsIncome.Current as IncomeStatistical;
            if (ic != null)
            {
                incomeDetailModelBindingSource.DataSource = service.getIncomeDetailModel(start,end,ic.TourId);
                listICDetail = incomeDetailModelBindingSource.DataSource as List<IncomeDetailModel>;
                dtgGITIncome.Refresh();
            }
        }

        private void btnStatistic_Click(object sender, EventArgs e)
        {
            DateTime start = DateTime.ParseExact(dtpFrom.Text, "dd-MM-yyyy", null);
            DateTime end = DateTime.ParseExact(dtpTo.Text, "dd-MM-yyyy", null);
            bdsIncome.DataSource = service.getIncomeModel(start, end);
            listICOrigin = bdsIncome.DataSource as List<IncomeStatistical>;
            dtgTourIncome.Refresh();
        }
    }
}
