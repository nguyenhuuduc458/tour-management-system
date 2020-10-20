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
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhanLop.UI.GroupInclusiveTourUI
{
    public partial class GroupInclusiveTourFRM : Form
    {
        //Services
        GroupInclusiveTourServices groupInclusiveTourServices = GroupInclusiveTourServices.getInstance();
        CustomerServices customerServices = CustomerServices.getInstance();
        GITDetailServices gITDetailServices = GITDetailServices.getInstance();
        public GroupInclusiveTourFRM()
        {
            InitializeComponent();
        }
        public void LoadData()
        {
            bdsGIT.DataSource = groupInclusiveTourServices.GetAll();
            dtgCustomer.DataSource = customerServices.GetAll();

        }
        private void GroupInclusiveTourFRM_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void dtgGIT_CurrentCellChanged(object sender, EventArgs e)
        {
            GroupInclusiveTour groupInclusiveTour = bdsGIT.Current as GroupInclusiveTour;
            txtGITId.Text = groupInclusiveTour.GITId;
            txtGITName.Text = groupInclusiveTour.GITName;
            txtTourId.Text = groupInclusiveTour.TourId;
            dtpStartDate.Value = groupInclusiveTour.StartDate;
            dtpEndDate.Value = groupInclusiveTour.EndDate;
            // Get CustomerID List
            List<Customer> customers = gITDetailServices.GetAll()
                .Where(x => x.GITId == groupInclusiveTour.GITId)
                .ToList();
            dtgCustomersGIT.DataSource = customerServices.GetAll().Where(c => c.CustomerId.Contains()

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtGITId.Text = "";
            txtGITName.Text = "";
            txtTourId.Text = "";
            dtpStartDate.Value = DateTimePicker.MinimumDateTime;
            dtpEndDate.Value = DateTimePicker.MaximumDateTime;
        }

        private void CustomerFRM_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dtgGIT_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}