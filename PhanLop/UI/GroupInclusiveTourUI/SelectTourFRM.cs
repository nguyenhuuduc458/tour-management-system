using Bunifu.Framework.UI;
using BUS.Services;
using DTO;
using DTO.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utils;

namespace PhanLop.UI.GroupInclusiveTourUI
{
    public partial class SelectTourFRM : Form
    {
        #region CUSTOM VARIABLES
        TourServices tourServices = TourServices.getInstance();
        TourPriceServices tourPriceSevices = TourPriceServices.getInstance();
        
        
        #endregion

        public SelectTourFRM()
        {
            InitializeComponent();
        }

        private void CustomerFRM_Load(object sender, EventArgs e)
        {
            bdsTour.DataSource = tourServices.getModel();
            dtgTour.Refresh();
        }

        private void dtgTour_CurrentCellChanged(object sender, EventArgs e)
        {
            TourModel model = bdsTour.Current as TourModel;
            DateTime now = DateTime.Now;
            DateTime today = DateTime.ParseExact(now.ToString("dd/MM/yyyy"), "dd/MM/yyyy", null);

            if (model!= null)
            {
                TourPrice tp = tourPriceSevices.GetById(model.TourPriceId);
                txtTourId.Text = model.TourId;
                txtTourName.Text = model.TourName;
                txtTourPrice.Text = FormatMoney.format(model.TourPrice);
                txtTourTypeName.Text = model.TourTypeName;
                txtTourDep.Text = model.TourDep;
                txtTourDes.Text = model.TourDes;
                txtTourFeature.Text = model.TourFeature;

                txtStartDateTourPrice.Text = tp.StartDate.ToString();
                txtEndDateTourPrice.Text = tp.EndDate.ToString();
                
                if (today < tp.EndDate)
                {
                    txtStatusTourPrice.Text = "Còn áp dụng";
                }
                else
                {
                    txtStatusTourPrice.Text = "Hết áp dụng";
                }

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            
            btnCancel_Click(sender, e);
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            TourModel model = bdsTour.Current as TourModel;
            GITUC.TourIdInt = model.Id;
            GITUC.TourIdString = model.TourId;
                this.Close();

        }

        private void txtSearchTour_TextChanged(object sender, EventArgs e)
        {
            //if (txtSearchTour.Text == "")
            //    bdsCustomer.DataSource = customerServices.GetAll();
            //else
            //{
            //    bdsCustomer.DataSource = customerServices.searchByName(txtSearchTour.Text);
            //}
            string search = txtSearchTour.Text;
            if(!string.IsNullOrEmpty(search))
            {
                bdsTour.DataSource = tourServices.searchName(search);
                dtgTour.Refresh();
            }
            {
                bdsTour.DataSource = tourServices.getModel();
                dtgTour.Refresh();

            }
        }

        #region OTHER FUNCTIONS

        #endregion
    }
}