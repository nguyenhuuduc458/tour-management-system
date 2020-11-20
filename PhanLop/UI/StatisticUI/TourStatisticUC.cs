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
using DTO;
using DTO.Models;

namespace PhanLop.UI.StatisticUI
{
    public partial class TourStatisticUC : UserControl
    {
        StatisticalServices services = StatisticalServices.getInstance();
        List<TourStatisticalModel> listTourOrigin = new List<TourStatisticalModel>();
        List<GITOfTourModel> listDetailOrigin = new List<GITOfTourModel>();

        DateTime start;
        DateTime end ;

        public TourStatisticUC()
        {
            InitializeComponent();
        }

        private void TourStatisticUC_Load(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);   // get the first day of the current month
            var endDate = startDate.AddMonths(1).AddDays(-1);       // get the last day of the current month

            dtpFrom.Value = startDate;
            dtpTo.Value = endDate;

            btnStatistic_Click(sender, e);
        }

        private void txtSearchTour_TextChanged(object sender, EventArgs e)
        {
            //string search = txtSearchGITExpense.Text;
            //if (!String.IsNullOrEmpty(search))
            //{
            //    List<ExpenseStatisticalModel> listForSearch = listExpenseOrigin;
            //    bdsGITExpense.DataSource = listForSearch.Where(x => x.GITName.ToUpper().Contains(search.ToUpper()));
            //    dtgGITTotalExpense.Refresh();
            //}
            //else
            //{
            //    bdsGITExpense.DataSource = listExpenseOrigin;
            //}
            string search = txtSearchTour.Text;

            if (!string.IsNullOrEmpty(search))
            {
                List<TourStatisticalModel> listForSearch = listTourOrigin;
                bdsTour.DataSource = listForSearch.Where(x => x.TourName.ToUpper().Contains(search.ToUpper()));
                dtgTour.Refresh();
            }
            else
            {
                bdsTour.DataSource = listTourOrigin;
                dtgTour.Refresh();
            }
        }

        private void txtSearchGITOfTour_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearchGITOfTour.Text;
            if(!string.IsNullOrEmpty(search))
            {
                List<GITOfTourModel> listForSearch = listDetailOrigin;
                bdsGITOfTour.DataSource = listForSearch.Where(x => x.GITName.ToUpper().Contains(search.ToUpper()));
                dtgTGWithGIT.Refresh();
            }
            else
            {
                bdsGITOfTour.DataSource = listDetailOrigin;
                dtgTGWithGIT.Refresh();
            }
        }

        private void dtgTour_CurrentCellChanged(object sender, EventArgs e)
        {
            TourStatisticalModel t = bdsTour.Current as TourStatisticalModel;
            if(t != null)
            {
                bdsGITOfTour.DataSource = services.getTourDetailModel(start, end,t.TourId);
                listDetailOrigin = bdsGITOfTour.DataSource as List<GITOfTourModel>;
                dtgTGWithGIT.Refresh();
            }
            else
            {
                bdsGITOfTour.DataSource = null;
                dtgTGWithGIT.Refresh();
            }
        }

        private void btnStatistic_Click(object sender, EventArgs e)
        {
            bdsTour.DataSource = services.getTourModel(start, end);
            listTourOrigin = bdsTour.DataSource as List<TourStatisticalModel>;
            dtgTour.Refresh();
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            start= DateTime.ParseExact(dtpFrom.Text, "dd-MM-yyyy", null);
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            end = DateTime.ParseExact(dtpTo.Text, "dd-MM-yyyy", null);
        }
    }
}
