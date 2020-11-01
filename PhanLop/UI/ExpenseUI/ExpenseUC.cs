using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using BUS.Services;
using System.Text.RegularExpressions;
using System.Globalization;

namespace PhanLop.UI.ExpenseUI
{
    public partial class ExpenseUC : UserControl
    {
        //Services
        GroupInclusiveTourServices groupInclusiveTourServices = GroupInclusiveTourServices.getInstance();
        ExpenseServices expenseServices = ExpenseServices.getInstance();
        ExpenseTypeServices expenseTypeServices = ExpenseTypeServices.getInstance();
        GroupInclusiveTour groupInclusiveTour = new GroupInclusiveTour();
        private static CultureInfo culture = new CultureInfo("vi-VN");
        public ExpenseUC()
        {
            InitializeComponent();
        }

        public void loadData()
        {
            bdsGIT.DataSource = groupInclusiveTourServices.GetAll();
        }

        private void ExpenseUC_Load(object sender, EventArgs e)
        {
            bdsGIT.DataSource = groupInclusiveTourServices.GetAll();
            cbExpenseTypeName.DataSource = expenseTypeServices.GetAll();
        }

        //private bool checktextboxfortour()
        //{
        //    if (string.isnullorempty(txtexpenseid.text))
        //    {
        //        messagebox.show("vui lòng nhập mã tour");
        //        txtexpenseid.focus();
        //        return false;
        //    }
        //    else if (string.isnullorempty(txtexpensevalue.text))
        //    {
        //        messagebox.show("vui lòng nhập tên tour");
        //        txtexpensevalue.focus();
        //        return false;
        //    }
        //    else if (string.isnullorempty(txtexpensenote.text))
        //    {
        //        messagebox.show("vui lòng nhập đặc điểm tour");
        //        txtexpensenote.focus();
        //        return false;
        //    }
        //    else if (string.isnullorempty(txttourdep.text))
        //    {
        //        messagebox.show("vui lòng nhập điểm khởi hành");
        //        txttourdep.focus();
        //        return false;
        //    }
        //    else if (string.isnullorempty(txttourdes.text))
        //    {
        //        messagebox.show("vui lòng nhập điểm đến");
        //        txttourdes.focus();
        //        return false;
        //    }

        //    return true;
        //}

        //private bool checkLbTourDetail()
        //{
        //    if (lbTourDetail.Items.Count > 0)
        //        return true;
        //    return false;
        //}
        private void dtgExpenseList_CurrentCellChanged(object sender, EventArgs e)
        {

        }

        private void btnInsertExpense_Click(object sender, EventArgs e)
        {
            Expense expense = new Expense();
            //Console.WriteLine(cbExpenseTypeName.SelectedValue.ToString());
            expense.ExpenseTypeId = expenseTypeServices.GetIdFromName(cbExpenseTypeName.SelectedValue.ToString());
            expense.Value = moneyStringToNumber(txtExpenseValue.Text);
            expense.GITId = groupInclusiveTour.GITId;
            expenseServices.Insert(expense);
            MessageBox.Show("Thêm chi phí theo đoàn khách thành công.");
        }
        private string formatMoney(double money)
        {
            return String.Format("{0:0,0}", money);
        }
        private double moneyStringToNumber(string money)
        {
            return Convert.ToDouble(money, culture);
        }
        private void btnUpdateExpense_Click(object sender, EventArgs e)
        {

        }

        private void btnClearExpense_Click(object sender, EventArgs e)
        {

        }

        private void cbExpenseTypeName_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void dtgExpenseList_CurrentCellChanged_1(object sender, EventArgs e)
        {

        }

        private void cbExpenseShow_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dtgGITList_CurrentCellChanged(object sender, EventArgs e)
        {
            groupInclusiveTour = bdsGIT.Current as GroupInclusiveTour;
            bdsExpense.DataSource = expenseServices.GetByGITId(groupInclusiveTour.GITId);
        }

        private void cbShowGIT_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
