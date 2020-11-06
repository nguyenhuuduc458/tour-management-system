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

namespace PhanLop.UI.GroupInclusiveTourUI
{
    public partial class GroupInclusiveTourFRM : Form
    {
        //Services
        GroupInclusiveTourServices groupInclusiveTourServices = GroupInclusiveTourServices.getInstance();
        CustomerServices customerServices = CustomerServices.getInstance();
        GITDetailServices gITDetailServices = GITDetailServices.getInstance();
        TourServices tourServices = TourServices.getInstance();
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
            if (groupInclusiveTour != null)
            {
                txtGITId.Text = groupInclusiveTour.GITId;
                txtGITName.Text = groupInclusiveTour.GITName;
                txtTourId.Text = tourServices.GetTourIdFromId(groupInclusiveTour.TourId);
                dtpStartDate.Value = groupInclusiveTour.StartDate;
                dtpEndDate.Value = groupInclusiveTour.EndDate;
                //Load customers from GITID
                dtgCustomersGIT.DataSource = gITDetailServices.getCustomerIDfromGITID(groupInclusiveTour.Id);
            }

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
            if (!tourServices.isTourIdExist(txtTourId.Text))
            {
                MessageBox.Show("Mã tour không tồn tại, vui lòng kiểm tra lại.");
            }
            else
            {
                GroupInclusiveTour addGIT = new GroupInclusiveTour();
                addGIT.TourId =  tourServices.GetIdFromTourId(txtTourId.Text);
                addGIT.GITName = txtGITName.Text;
                addGIT.StartDate = dtpStartDate.Value;
                addGIT.EndDate = dtpEndDate.Value;
                addGIT.GITId = GenerateGITID(addGIT);
                if (groupInclusiveTourServices.isGITIDExist(addGIT.GITId))
                {
                    MessageBox.Show("Đoàn khách du lịch đã tồn tại, vui lòng kiểm tra lại hoặc đổi tên đoàn mới.");
                    return;
                }
                groupInclusiveTourServices.Insert(addGIT);
                bdsGIT.DataSource = groupInclusiveTourServices.GetAll();
                MessageBox.Show("Thêm đoàn thành công");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (groupInclusiveTourServices.isGITIDExist(txtGITId.Text))
            {
                if (!tourServices.isTourIdExist(txtTourId.Text))
                {
                    MessageBox.Show("Mã tour không tồn tại, vui lòng kiểm tra lại.");
                }
                else
                {
                    GroupInclusiveTour updateGIT = bdsGIT.Current as GroupInclusiveTour;
                    //updateGIT.Id = 2;
                    if (!updateGIT.GITId.Equals(txtGITId.Text))
                    {
                        MessageBox.Show("Sai mã đoàn so với dòng được chọn.");
                    }
                    else
                    {
                        updateGIT.GITName = txtGITName.Text;
                        updateGIT.TourId = tourServices.GetIdFromTourId(txtTourId.Text);
                        updateGIT.StartDate = dtpStartDate.Value;
                        updateGIT.EndDate = dtpEndDate.Value;
                        updateGIT.GITId = GenerateGITID(updateGIT);
                        if (groupInclusiveTourServices.isGITIDExist(updateGIT.GITId))
                        {
                            MessageBox.Show("Đoàn khách du lịch đã tồn tại, vui lòng kiểm tra lại hoặc đổi tên đoàn mới.");
                            return;
                        }
                        groupInclusiveTourServices.Update(updateGIT);
                        bdsGIT.DataSource = groupInclusiveTourServices.GetAll();
                        MessageBox.Show("Sửa đoàn khách thành công.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Mã đoàn khách không tồn tại.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            GroupInclusiveTour deleteGIT = bdsGIT.Current as GroupInclusiveTour;
            DialogResult dialogResult = MessageBox.Show("Bạn có thật sự muốn xóa đoàn khách này?", "Xóa", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                groupInclusiveTourServices.Delete(deleteGIT);
                bdsGIT.DataSource = groupInclusiveTourServices.GetAll();
                MessageBox.Show("Xóa đoàn khách thành công.");
            }
        }
        public string GenerateGITID(GroupInclusiveTour git)
        {
            string result = "";
            result = "GIT_" + convertToUnSign3(git.GITName).ToLower() + "_" + git.StartDate.Day.ToString("D2") + git.StartDate.Month.ToString("D2")+ git.StartDate.Year.ToString("D2")
                    + git.EndDate.Day.ToString("D2") + git.EndDate.Month.ToString("D2")+ git.EndDate.Year.ToString("D2");
            return result;
        }
        public string convertToUnSign3(string s)
        {
            Regex regex = new Regex("\\p{IsCombiningDiacriticalMarks}+");
            string temp = s.Normalize(NormalizationForm.FormD);
            return regex.Replace(temp, String.Empty).Replace('\u0111', 'd').Replace('\u0110', 'D');
        }

        private void txtSearchGIT_OnValueChanged(object sender, EventArgs e)
        {
            bdsGIT.DataSource = groupInclusiveTourServices.SearchByName(txtSearchGIT.Text);
        }
    }
}