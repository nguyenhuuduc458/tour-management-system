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

namespace PhanLop.UI.TourUI
{
    public partial class TourUC : UserControl
    {
        public TourUC()
        {
            InitializeComponent();
        }

        public void loadData()
        {
            // tour
            //TourServices tourServices = TourServices.getInstance();
            //bdsTour.DataSource = tourServices.GetAll();
            //dtgTour.DataSource = bdsTour;

            // tour type
            TourTypeServices tourTypeServices = TourTypeServices.getInstance();
            bdsTourType.DataSource = tourTypeServices.GetAll();
        }

        private void TourUC_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void dtgTour_CurrentCellChanged(object sender, EventArgs e)
        {
            //Tour t = bdsTour.Current as Tour;
            //txtTourName.Text = t.TourName;
            //txtTourId.Text = t.TourId;
            //cbTourTypeId.SelectedValue = t.TourTypeId;
            //txtTourDep.Text = t.TourDep;
            //txtTourDes.Text = t.TourDes;
            //txtTourFeature.Text = t.TourFeature;
            //dtpStartDateTour.Value = (DateTime)t.StartDate;
            //dtpEndDateTour.Value = (DateTime)t.EndDate;
        }
    }
}
