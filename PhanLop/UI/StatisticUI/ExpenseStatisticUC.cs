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
    public partial class ExpenseStatisticUC : UserControl
    {
        StatisticalServices service = StatisticalServices.getInstance();
        ExpenseTypeServices expenseTypeServices = ExpenseTypeServices.getInstance();
        List<ExpenseStatisticalModel> listExpenseOrigin = new List<ExpenseStatisticalModel>();
        List<ExpenseModel> listExpenseDetailOrigin = new List<ExpenseModel>();

        public ExpenseStatisticUC()
        {
            InitializeComponent();
        }

        private void ExpenseStatisticUC_Load(object sender, EventArgs e)
        {
            bdsExpenseType.DataSource = expenseTypeServices.GetAll();
            bdsExpenseType.Add(new ExpenseType("Tất cả"));
            bdsExpenseType.MoveLast();

            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);   // get the first day of the current month
            var endDate = startDate.AddMonths(1).AddDays(-1);       // get the last day of the current month

            dtpFrom.Value = startDate;
            dtpTo.Value = endDate;

            btnStatistic_Click(sender, e);
        }

        private void txtSearchGIT_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearchGITExpense.Text;
            if (!String.IsNullOrEmpty(search))
            {
                List<ExpenseStatisticalModel> listForSearch = listExpenseOrigin;
                bdsGITExpense.DataSource = listForSearch.Where(x => x.GITName.ToUpper().Contains(search.ToUpper()));
                dtgGITTotalExpense.Refresh();
            }
            else
            {
                bdsGITExpense.DataSource = listExpenseOrigin;
            }

        }

        private void txtSearchGITExpenseDetail_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearchGITExpenseDetail.Text;
            
            if(!String.IsNullOrEmpty(search))
            {
                List<ExpenseModel> listForSearch = listExpenseDetailOrigin;
                bdsGITExpenseDetail.DataSource = listForSearch.Where(x => x.ExpenseTypeName.ToUpper().Contains(search.ToUpper()));
                dtgGITExpenseDetail.Refresh();
            }
            else
            {
                bdsGITExpenseDetail.DataSource = listExpenseDetailOrigin;
                dtgGITExpenseDetail.Refresh();
            }
        }

        private void dtgGITTotalExpense_CurrentCellChanged(object sender, EventArgs e)
        {
            ExpenseStatisticalModel ex = bdsGITExpense.Current as ExpenseStatisticalModel;
            if(ex != null)
            {
                bdsGITExpenseDetail.DataSource = service.getExpenseDetailModel(ex.GITId);
                listExpenseDetailOrigin = bdsGITExpenseDetail.DataSource as List<ExpenseModel>;
                dtgGITExpenseDetail.Refresh();
            }
            else
            {
                bdsGITExpenseDetail.DataSource = null;
                dtgGITExpenseDetail.Refresh();
            }
        }

        private void cbExpenseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string search = cbExpenseType.Text;
            if(!string.IsNullOrEmpty(search))
            {
                if(!search.Equals("Tất cả"))
                {
                    List<ExpenseModel> listForSearch = listExpenseDetailOrigin;
                    bdsGITExpenseDetail.DataSource = listForSearch.Where(x => x.ExpenseTypeName.Equals(search) );
                    dtgGITExpenseDetail.Refresh();
                }
                else
                {
                    bdsGITExpenseDetail.DataSource = listExpenseDetailOrigin;
                    dtgGITExpenseDetail.Refresh();
                }
            }
        }

        private void btnStatistic_Click(object sender, EventArgs e)
        {
            DateTime start = DateTime.ParseExact(dtpFrom.Text, "dd-MM-yyyy", null);
            DateTime end = DateTime.ParseExact(dtpTo.Text, "dd-MM-yyyy", null);
            bdsGITExpense.DataSource = service.getExpenseModel(start, end);
            listExpenseOrigin = bdsGITExpense.DataSource as List<ExpenseStatisticalModel>;
            dtgGITTotalExpense.Refresh();
        }
    }
}
