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
using Utils;

namespace PhanLop.UI.TourUI
{
    public partial class TourTypeUC : UserControl
    {
        //Services
        private TourTypeServices tourTypeServices = TourTypeServices.getInstance();

        #region CUSTOM VARIABLES
        private string tourTypeId;
        private string tourTypeName;
        #endregion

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
            if(tourType != null)
            {
                txtTourTypeId.Text = tourType.TourTypeId;
                txtTourTypeName.Text = tourType.TourTypeName;
            }
        }

        private void btnClearTourType_Click(object sender, EventArgs e)
        {
            txtTourTypeId.Text = "";
            txtTourTypeName.Text = "";
            
            txtTourTypeId.Focus();   
        }

        private void btnInsertTourType_Click(object sender, EventArgs e)
        {
            if (validateInput())
            {
                TourType t = new TourType();
                t.TourTypeId = txtTourTypeId.Text;
                t.TourTypeName = txtTourTypeName.Text;

                tourTypeServices.Insert(t);

                // reset
                bdsTourType.DataSource = tourTypeServices.GetAll();
                dtgTourType.Refresh();

                // set the datagridview to select the last row
                int totalRows = dtgTourType.RowCount;
                int lastIndex = totalRows - 1;

                if (totalRows > 0 && lastIndex > 0)
                {
                    dtgTourType.ClearSelection();
                    dtgTourType.Rows[lastIndex].Selected = true;
                }

                MessageBox.Show("Thêm thành công!");
            }
        }

        private void btnUpdateTourType_Click(object sender, EventArgs e)
        {
            if (validateInput())
            {
                TourType t = bdsTourType.Current as TourType;
                t.TourTypeId = txtTourTypeId.Text;
                t.TourTypeName = txtTourTypeName.Text;

                tourTypeServices.Update(t);
                MessageBox.Show("Sửa thành công!");

                bdsTourType.DataSource = tourTypeServices.GetAll();
                dtgTourType.Refresh();
            }
        }

        private void txtSearchTourType_TextChanged(object sender, EventArgs e)
        {
            bdsTourType.DataSource = tourTypeServices.searchName(txtSearchTourType.Text);
            dtgTourType.Refresh();
        }

        private void cbTourTypeShow_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTourTypeShow.SelectedIndex.ToString() != null)
            {
                int index = cbTourTypeShow.SelectedIndex;
                int rows = Int32.Parse(cbTourTypeShow.Items[index].ToString());
                //bdsTourType.DataSource = tourTypeServices.;
            }
        }

        private bool validateInput()
        {
            tourTypeId = txtTourTypeId.Text;
            tourTypeName = txtTourTypeName.Text;

            if (String.IsNullOrEmpty(tourTypeId) || String.IsNullOrEmpty(tourTypeName))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return false;
            }
            else if (!InputChecker.isWord(tourTypeName))
            {
                MessageBox.Show("Tên loại tour không hợp lệ.");
                txtTourTypeId.Focus();
                return false;
            }

            return true;
        }
    }
}
