using Bunifu.Framework.UI;
using BUS.Services;
using DTO;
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

        #endregion

        public SelectTourFRM()
        {
            InitializeComponent();
        }

        private void CustomerFRM_Load(object sender, EventArgs e)
        {
            
        }

        private void dtgTour_CurrentCellChanged(object sender, EventArgs e)
        {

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
            // luu cai ma tour vao dau do vi du tao ham getTourId de
            // set tourid cho cai combobox ben ngoai
        }

        private void txtSearchTour_TextChanged(object sender, EventArgs e)
        {
            //if (txtSearchTour.Text == "")
            //    bdsCustomer.DataSource = customerServices.GetAll();
            //else
            //{
            //    bdsCustomer.DataSource = customerServices.searchByName(txtSearchTour.Text);
            //}
        }

        #region OTHER FUNCTIONS

        #endregion
    }
}