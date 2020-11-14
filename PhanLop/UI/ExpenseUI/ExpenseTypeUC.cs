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
using DTO.Models;
using System.Text.RegularExpressions;
using System.Globalization;

namespace PhanLop.UI.ExpenseUI
{
    public partial class ExpenseTypeUC : UserControl
    {
        //Services
        ExpenseTypeServices expenseTypeServices = ExpenseTypeServices.getInstance();

        #region CUSTOM VARIABLES
        string expenseTypeId;
        string expenseTypeName;
        #endregion


        public ExpenseTypeUC()
        {
            InitializeComponent();
        }

        public void loadData()
        {
            bdsExpenseType.DataSource = expenseTypeServices.GetAll();
        }

        private void ExpenseTypeUC_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void btnInsertExpenseType_Click(object sender, EventArgs e)
        {
            if(validInput())
            {
                ExpenseType et = new ExpenseType();
                et.ExpenseTypeId = txtExpenseTypeId.Text;
                et.ExpenseTypeName = txtExpenseTypeName.Text;
                expenseTypeServices.Insert(et);

                // reset
                bdsExpenseType.DataSource = expenseTypeServices.GetAll();
                dtgExpenseType.Refresh();

                // set the datagridview to select the last row
                int totalRows = dtgExpenseType.RowCount;
                int lastIndex = totalRows - 1;

                if (totalRows > 0 && lastIndex > 0)
                {
                    dtgExpenseType.ClearSelection();
                    dtgExpenseType.Rows[lastIndex].Selected = true;
                }

                MessageBox.Show("Thêm loại chi phí thành công");
            }
        }

        private void btnUpdateExpenseType_Click(object sender, EventArgs e)
        {
            if(validInput())
            {
                ExpenseType et = bdsExpenseType.Current as ExpenseType;
                et.ExpenseTypeId = txtExpenseTypeId.Text;
                et.ExpenseTypeName = txtExpenseTypeName.Text;
                expenseTypeServices.Update(et);
                MessageBox.Show("Sửa thành công");

                // reset
                bdsExpenseType.DataSource = expenseTypeServices.GetAll();
                dtgExpenseType.Refresh();
            }
        }

        private void btnClearExpenseType_Click(object sender, EventArgs e)
        {
            txtExpenseTypeName.Text = "";
            txtExpenseTypeId.Text = "";
            txtExpenseTypeId.Focus();

        }

        private void dtgExpenseType_CurrentCellChanged(object sender, EventArgs e)
        {
            ExpenseType et = bdsExpenseType.Current as ExpenseType;
            if(et != null)
            {
                txtExpenseTypeId.Text = et.ExpenseTypeId;
                txtExpenseTypeName.Text = et.ExpenseTypeName;
            }
        }

        //private void cbExpenseTypeShow_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    bdsExpenseType.Take(Int32.Parse(cbExpenseTypeShow.Text));
        //    dtgExpenseType.Refresh();
        //}

        private void txtSearchExpenseType_TextChanged(object sender, EventArgs e)
        {
            bdsExpenseType.DataSource = expenseTypeServices.searchName(txtSearchExpenseType.Text);
            dtgExpenseType.Refresh();
        }

        #region VALID INPUT
        private bool validInput()
        {
            expenseTypeId = txtExpenseTypeId.Text;
            expenseTypeName = txtExpenseTypeName.Text;
            
            if(String.IsNullOrEmpty(expenseTypeName) || String.IsNullOrEmpty(expenseTypeId) )
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return false;
            }

            return true;
        }
        #endregion

    }
}
