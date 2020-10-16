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

namespace PhanLop.UI.TourUI
{
    public partial class TourTypeUC : UserControl
    {
        //Services
        private TourTypeServices tourTypeServices = TourTypeServices.getInstance();
        
        public TourTypeUC()
        {
            InitializeComponent();
        }

        public void loadData()
        {
            // tour type
            bdsTourType.DataSource = tourTypeServices.GetAll();

        }

        private void TourTypeUC_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void dtgTourType_CurrentCellChanged(object sender, EventArgs e)
        {
            TourType tourType = bdsTourType.Current as TourType;

            txtTourTypeId.Text = tourType.TourTypeId;
            txtTourTypeName.Text = tourType.TourTypeName;
        }

        private void btnClearTourType_Click(object sender, EventArgs e)
        {
            txtTourTypeId.Text = "";
            txtTourTypeName.Text = "";
            
            txtTourTypeId.Focus();   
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
            if (cbTourShow.SelectedIndex.ToString() != null)
            {
                int index = cbTourShow.SelectedIndex;
                int rows = Int32.Parse(cbTourShow.Items[index].ToString());
                //bdsTourType.DataSource = tourTypeServices.;
            }
        }

        private void btnInsertTourType_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdateTourType_Click(object sender, EventArgs e)
        {

        }

    }
}
