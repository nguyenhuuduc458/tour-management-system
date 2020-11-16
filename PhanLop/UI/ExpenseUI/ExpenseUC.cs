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
using Utils;

namespace PhanLop.UI.ExpenseUI
{
    public partial class ExpenseUC : UserControl
    {
        // services
        GroupInclusiveTourServices groupInclusiveTourServices = GroupInclusiveTourServices.getInstance();
        ExpenseServices expenseServices = ExpenseServices.getInstance();
        ExpenseTypeServices expenseTypeServices = ExpenseTypeServices.getInstance();
        GroupInclusiveTour groupInclusiveTour = new GroupInclusiveTour();

        #region CUSTOM VARIABLES
        private static CultureInfo culture = new CultureInfo("vi-VN");
        private string expenseValue;
        private string total;
        #endregion

        public ExpenseUC()
        {
            InitializeComponent();
        }

        private void ExpenseUC_Load(object sender, EventArgs e)
        {
            loadData();
        }

        public void loadData()
        {
            bdsGIT.DataSource = groupInclusiveTourServices.GetAll();

            bdsExpenseType.DataSource = expenseTypeServices.GetAll();
            cbExpenseTypeName.DataSource = bdsExpenseType;
        }

        #region EXPENSE

        private void dtgExpenseList_CurrentCellChanged(object sender, EventArgs e)
        {
            Expense expense = bdsExpense.Current as Expense;
            if (expense != null)
            {
                txtExpenseId.Text = expense.ExpenseId.ToString();
                
                txtExpenseTypeId.Text = expense.ExpenseType.ExpenseTypeId;
                cbExpenseTypeName.SelectedValue = expense.ExpenseType.ExpenseTypeName;
                txtExpenseValue.Text = expense.Value.ToString();

                total = FormatMoney.format(expenseServices.
                                           GetSumValueByETIdAndGITId(expense.ExpenseTypeId,
                                           expense.GITId));
                txtTotal.Text = total;
            }
        }

        private void btnInsertExpense_Click(object sender, EventArgs e)
        {
            if (validateInputForExpense())
            {
                Expense expense = new Expense();
                //MessageBox.Show(cbExpenseTypeName.SelectedValue.ToString());
                //Actually is from TypeId
                expense.ExpenseTypeId = expenseTypeServices.GetIdFromName(cbExpenseTypeName.SelectedValue.ToString());
                //expense.ExpenseTypeId = 1;
                expense.Value = FormatMoney.moneyStringToNumber(txtExpenseValue.Text);
                expense.GITId = groupInclusiveTour.Id;
                expenseServices.Insert(expense);

                // reset
                bdsExpense.DataSource = expenseServices.GetAllByGITId(groupInclusiveTour.Id);
                dtgExpenseList.Refresh();

                //// set datagridview to select the last row
                //int totalRows = dtgExpenseList.RowCount;
                //int lastIndex = totalRows - 1;

                //if (totalRows > 0 && lastIndex > 0)
                //{
                //    dtgExpenseList.ClearSelection();
                //    dtgExpenseList.Rows[lastIndex].Selected = true;
                //}

                MessageBox.Show("Thêm chi phí theo đoàn khách thành công!");
            }
        }

        private void btnUpdateExpense_Click(object sender, EventArgs e)
        {
            if (validateInputForExpense())
            {
                Expense expense = bdsExpense.Current as Expense;
                expense.Value = FormatMoney.moneyStringToNumber(txtExpenseValue.Text);
                expense.ExpenseTypeId = expenseTypeServices.GetIdFromName(cbExpenseTypeName.SelectedValue.ToString());

                expenseServices.Update(expense);

                // reset
                bdsExpense.DataSource = expenseServices.GetAllByGITId(groupInclusiveTour.Id);
                dtgExpenseList.Refresh();

                MessageBox.Show("Sửa chi phí theo đoàn thành công!");
            }
        }

        private void btnClearExpense_Click(object sender, EventArgs e)
        {
            txtExpenseValue.Text = "";
            txtExpenseId.Text = "";
            txtExpenseTypeId.Text = "";
            txtTotal.Text = "";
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

        private void cbShowExpense_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtSearchExpense_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchExpense.Text != "")
            {
                int id;
                Int32.TryParse(txtSearchExpense.Text, out id);
                bdsExpense.DataSource = expenseServices.GetAllByIdAndGITId(id, groupInclusiveTour.Id);
                dtgExpenseList.Refresh();
            }
            else
            {
                bdsExpense.DataSource = expenseServices.GetAllByGITId(groupInclusiveTour.Id);
                dtgExpenseList.Refresh();
            }
        }

        #endregion

        #region GIT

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

        private void txtSearchGIT_TextChanged(object sender, EventArgs e)
        {
            bdsGIT.DataSource = groupInclusiveTourServices.SearchByName(txtSearchGIT.Text);
            dtgGITList.Refresh();
        }

        #endregion

        #region OTHER FUNCTIONS

        private bool validateInputForExpense()
        {
            expenseValue = txtExpenseValue.Text;
            
            if (String.IsNullOrEmpty(expenseValue))
            {
                MessageBox.Show("Vui lòng nhập giá trị của chi phí.");
                txtExpenseValue.Focus();
                return false;
            }
            else if (!InputChecker.isMoney(expenseValue))
            {
                MessageBox.Show("Giá trị của chi phí không hợp lệ");
                txtExpenseValue.Focus();
                return false;
            }

            return true;
        }

        #endregion
    }
}
