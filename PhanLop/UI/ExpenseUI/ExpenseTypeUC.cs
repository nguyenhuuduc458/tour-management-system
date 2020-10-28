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
        

        public ExpenseTypeUC()
        {
            InitializeComponent();
        }

        public void loadData()
        {
            
        }

        private void ExpenseTypeUC_Load(object sender, EventArgs e)
        {

        }

        //private bool checkTextBoxForTour()
        //{
        //    if (String.IsNullOrEmpty(txtTourTypeId.Text))
        //    {
        //        MessageBox.Show("Vui lòng nhập mã tour");
        //        txtTourTypeId.Focus();
        //        return false;
        //    }
        //    else if (String.IsNullOrEmpty(txtTourName.Text))
        //    {
        //        MessageBox.Show("Vui lòng nhập tên tour");
        //        txtTourName.Focus();
        //        return false;
        //    }
        //    else if (String.IsNullOrEmpty(txtTourFeature.Text))
        //    {
        //        MessageBox.Show("Vui lòng nhập đặc điểm tour");
        //        txtTourFeature.Focus();
        //        return false;
        //    }
        //    else if (String.IsNullOrEmpty(txtTourDep.Text))
        //    {
        //        MessageBox.Show("Vui lòng nhập điểm khởi hành");
        //        txtTourDep.Focus();
        //        return false;
        //    }
        //    else if (String.IsNullOrEmpty(txtTourDes.Text))
        //    {
        //        MessageBox.Show("Vui lòng nhập điểm đến");
        //        txtTourDes.Focus();
        //        return false;
        //    }

        //    return true;
        //}

        private void cbTourShow_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void btnInsertExpenseType_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdateExpenseType_Click(object sender, EventArgs e)
        {

        }

        private void btnClearExpenseType_Click(object sender, EventArgs e)
        {

        }

        private void dtgExpenseType_CurrentCellChanged(object sender, EventArgs e)
        {

        }
    }
}
