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
            Expense expense = bdsExpense.Current as Expense;
            if (expense != null)
            {
                txtExpenseId.Text = expense.ExpenseId.ToString();
                txtExpenseTypeId.Text = expense.ExpenseType.ExpenseTypeId;
                cbExpenseTypeName.SelectedValue = expense.ExpenseType.ExpenseTypeName;
                txtExpenseValue.Text = formatMoney(expense.Value);
                txtTotal.Text = formatMoney(expenseServices.GetSumValueByETIdAndGITId(expense.ExpenseTypeId, expense.GITId));
            }
        }

        private void btnInsertExpense_Click(object sender, EventArgs e)
        {
            Expense expense = new Expense();
            //Console.WriteLine(cbExpenseTypeName.SelectedValue.ToString());
            expense.ExpenseTypeId = expenseTypeServices.GetIdFromName(cbExpenseTypeName.SelectedValue.ToString());
            expense.Value = moneyStringToNumber(txtExpenseValue.Text);
            expense.GITId = groupInclusiveTour.Id;
            expenseServices.Insert(expense);
            MessageBox.Show("Thêm chi phí theo đoàn khách thành công.");
            bdsExpense.DataSource = expenseServices.GetAllByGITId(groupInclusiveTour.Id);
            dtgExpenseList.Refresh();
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
            Expense expense = bdsExpense.Current as Expense;
            expense.Value = moneyStringToNumber(txtExpenseValue.Text);
            expense.ExpenseTypeId = expenseTypeServices.GetIdFromName(cbExpenseTypeName.SelectedValue.ToString());
            expenseServices.Update(expense);
            MessageBox.Show("Sửa chi phí theo đoàn thành công");

            bdsExpense.DataSource = expenseServices.GetAllByGITId(groupInclusiveTour.Id);
            dtgExpenseList.Refresh();
        }

        private void btnClearExpense_Click(object sender, EventArgs e)
        {
            txtExpenseValue.Text = "";
        }

        private void cbExpenseTypeName_SelectedValueChanged(object sender, EventArgs e)
        {
            txtExpenseTypeId.Text = expenseTypeServices.GetTypeIdFromName(cbExpenseTypeName.SelectedValue.ToString());
        }

        private void cbExpenseShow_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dtgGITList_CurrentCellChanged(object sender, EventArgs e)
        {
            groupInclusiveTour = bdsGIT.Current as GroupInclusiveTour;
            if (groupInclusiveTour != null)
            {
                bdsExpense.DataSource = expenseServices.GetAllByGITId(groupInclusiveTour.Id);
            }
        }

        private void cbShowGIT_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnDeleteExpense_Click(object sender, EventArgs e)
        {
            Expense expense = bdsExpense.Current as Expense;
            DialogResult dialogResult = MessageBox.Show("Bạn có thật sự muốn xóa chi phi này của đoàn khách?", "Xóa", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                expenseServices.Delete(expense);
                MessageBox.Show("Xóa đoàn khách thành công.");
                bdsExpense.DataSource = expenseServices.GetAllByGITId(groupInclusiveTour.Id);
                dtgExpenseList.Refresh();
            }
        }

        private void txtSearchExpense_OnValueChanged(object sender, EventArgs e)
        {
            if (txtSearchExpense.Text != "")
            {
                int id;
                Int32.TryParse(txtSearchExpense.Text, out id);
                bdsExpense.DataSource = expenseServices.GetAllByIdAndGITId(id, groupInclusiveTour.Id);
            }
            else
            {
                bdsExpense.DataSource = expenseServices.GetAllByGITId(groupInclusiveTour.Id);
            }
        }

        private void txtSearchGIT_OnValueChanged(object sender, EventArgs e)
        {
            bdsGIT.DataSource = groupInclusiveTourServices.SearchByName(txtSearchGIT.Text);
        }
    }
}
