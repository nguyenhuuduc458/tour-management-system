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
    public partial class TourGuideStatisticUC : UserControl
    {
        StatisticalServices services = StatisticalServices.getInstance();
        List<TourGuideStatistical> listOrigin = new List<TourGuideStatistical>();
        List<TourGuideDetailStatistical> listDetailOrigin = new List<TourGuideDetailStatistical>();
        DateTime start;
        DateTime end;

        public TourGuideStatisticUC()
        {
            InitializeComponent();
        }

        private void TourGuideStatisticUC_Load(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);   // get the first day of the current month
            var endDate = startDate.AddMonths(1).AddDays(-1);       // get the last day of the current month

            dtpFrom.Value = startDate;
            dtpTo.Value = endDate;

            end = DateTime.ParseExact(dtpTo.Text, "dd-MM-yyyy", null);
            start = DateTime.ParseExact(dtpFrom.Text, "dd-MM-yyyy", null);


            btnStatistic_Click(sender, e);
        }

        private void txtSearchTourGuide_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearchTourGuide.Text;
            if (!String.IsNullOrEmpty(search))
            {
                List<TourGuideStatistical> listForSearch = listOrigin;
                bdsTourGuide.DataSource = listForSearch.Where(x => x.FirstName.ToUpper().Contains(search.ToUpper()) || x.LastName.ToUpper().Contains(search.ToUpper()));
                dtgTourGuide.Refresh();
            }
            else
            {
                bdsTourGuide.DataSource = listOrigin;
                dtgTourGuide.Refresh();
            }
        }

        private void txtTGWithGITDetail_TextChanged(object sender, EventArgs e)
        {
            //string search = txtSearchGITExpenseDetail.Text;

            //if(!String.IsNullOrEmpty(search))
            //{
            //    List<ExpenseModel> listForSearch = listExpenseDetailOrigin;
            //    bdsGITExpenseDetail.DataSource = listForSearch.Where(x => x.ExpenseTypeName.ToUpper().Contains(search.ToUpper()));
            //    dtgGITExpenseDetail.Refresh();
            //}
            //else
            //{
            //    bdsGITExpenseDetail.DataSource = listExpenseDetailOrigin;
            //    dtgGITExpenseDetail.Refresh();
            //}
        }

        private void dtgTourGuide_CurrentCellChanged(object sender, EventArgs e)
        {
            TourGuideStatistical ex = bdsTourGuide.Current as TourGuideStatistical;
            if (ex != null)
            {
                //MessageBox.Show(ex.TourGuideId + " " + ex.LastName);
                bdsTourGuideDetail.DataSource = services.getTourGuideDetailModel(start, end, ex.TourGuideId);
                listDetailOrigin = bdsTourGuideDetail.DataSource as List<TourGuideDetailStatistical>;
                dtgTGWithGIT.Refresh();
            }
            else
            {
                bdsTourGuideDetail.DataSource = null;
                dtgTGWithGIT.Refresh();
            }
        }

        private void btnStatistic_Click(object sender, EventArgs e)
        {
            bdsTourGuide.DataSource = services.getTourGuideModel(start, end);
            listOrigin = bdsTourGuide.DataSource as List<TourGuideStatistical>;
            dtgTourGuide.Refresh();
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            start = DateTime.ParseExact(dtpFrom.Text, "dd-MM-yyyy", null);
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            end = DateTime.ParseExact(dtpTo.Text, "dd-MM-yyyy", null);
        }
    }
}
