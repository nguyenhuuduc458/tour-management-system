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
    public partial class GroupInclusiveTourFRM : Form
    {
        // services
        GroupInclusiveTourServices groupInclusiveTourServices = GroupInclusiveTourServices.getInstance();
        CustomerServices customerServices = CustomerServices.getInstance();
        GITDetailServices gITDetailServices = GITDetailServices.getInstance();
        TourServices tourServices = TourServices.getInstance();

        #region CUSTOM VARIABLES
        private string tourId;
        private string gitName;
        private DateTime startDate;
        private DateTime endDate;
        #endregion

        public GroupInclusiveTourFRM()
        {
            InitializeComponent();
        }

        public void loadData()
        {
            bdsGIT.DataSource = groupInclusiveTourServices.GetAll();
            dtgCustomer.DataSource = customerServices.GetAll();

            bdsTourModel.DataSource = tourServices.GetAll();
            cbTourId.DataSource = bdsTourModel;
        }

        private void GroupInclusiveTourFRM_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        #region GIT

        private void dtgGIT_CurrentCellChanged(object sender, EventArgs e)
        {
            GroupInclusiveTour groupInclusiveTour = bdsGIT.Current as GroupInclusiveTour;

            if (groupInclusiveTour != null)
            {
                txtGITId.Text = groupInclusiveTour.GITId;
                txtGITName.Text = groupInclusiveTour.GITName;
                cbTourId.SelectedValue = tourServices.GetTourIdFromId(groupInclusiveTour.TourId);
                dtpStartDate.Value = groupInclusiveTour.StartDate;
                dtpEndDate.Value = groupInclusiveTour.EndDate;

                // load customers from GITID
                dtgCustomersGIT.DataSource = gITDetailServices.getCustomerIDfromGITID(groupInclusiveTour.Id);
            }

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            tourId = cbTourId.SelectedValue.ToString();

            if (validateInputForGIT())
            {
                GroupInclusiveTour addGIT = new GroupInclusiveTour();

                addGIT.TourId = tourServices.GetIdFromTourId(tourId);
                addGIT.GITName = txtGITName.Text;
                addGIT.StartDate = dtpStartDate.Value;
                addGIT.EndDate = dtpEndDate.Value;
                addGIT.GITId = generateGITID(addGIT.GITName,
                                             addGIT.StartDate,
                                             addGIT.EndDate);

                // check if exists inserted GIT in database
                if (groupInclusiveTourServices.isGITIDExist(addGIT.GITId))
                {
                    MessageBox.Show("Đoàn khách du lịch đã tồn tại, vui lòng kiểm tra lại hoặc đổi tên đoàn mới.");
                    return;
                }

                groupInclusiveTourServices.Insert(addGIT);

                // reset
                bdsGIT.DataSource = groupInclusiveTourServices.GetAll();
                dtgGIT.Refresh();

                // set the datagridview to select the last row
                int totalRows = dtgGIT.RowCount;
                int lastIndex = totalRows - 1;

                if (totalRows > 0 && lastIndex > 0)
                {
                    dtgGIT.ClearSelection();
                    dtgGIT.Rows[lastIndex].Selected = true;
                }

                MessageBox.Show("Thêm đoàn khách du lịch thành công!");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            tourId = cbTourId.SelectedValue.ToString();

            if (groupInclusiveTourServices.isGITIDExist(txtGITId.Text))
            {
                if (validateInputForGIT())
                {
                    GroupInclusiveTour updateGIT = bdsGIT.Current as GroupInclusiveTour;

                    if (!updateGIT.GITId.Equals(txtGITId.Text))
                    {
                        MessageBox.Show("Sai mã đoàn so với dòng được chọn.");
                        return;
                    }
                    else
                    {
                        updateGIT.GITName = txtGITName.Text;
                        updateGIT.TourId = tourServices.GetIdFromTourId(tourId);
                        updateGIT.StartDate = dtpStartDate.Value;
                        updateGIT.EndDate = dtpEndDate.Value;
                        updateGIT.GITId = generateGITID(updateGIT.GITName, 
                                                        updateGIT.StartDate, 
                                                        updateGIT.EndDate);

                        if (groupInclusiveTourServices.isGITIDExist(updateGIT.GITId))
                        {
                            MessageBox.Show("Đoàn khách du lịch đã tồn tại, vui lòng kiểm tra lại hoặc đổi tên đoàn mới.");
                            return;
                        }

                        // reset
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
            dtpStartDate.Value = DateTimePicker.MinimumDateTime;
            dtpEndDate.Value = DateTimePicker.MaximumDateTime;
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

        private void txtSearchGIT_TextChanged(object sender, EventArgs e)
        {
            bdsGIT.DataSource = groupInclusiveTourServices.SearchByName(txtSearchGIT.Text);
            dtgGIT.Refresh();
        }

        private void cbShowGIT_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        #endregion

        #region CUSTOMER
        private void txtSearchCustomer_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbShowCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        #endregion

        #region GIT DETAIL
        private void txtSearchGITDetail_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbShowGITDetail_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        #endregion

        #region OTHER FUNCTIONS

        private bool validateInputForGIT()
        {
            gitName = txtGITName.Text;

            if (String.IsNullOrEmpty(gitName))
            {
                MessageBox.Show("Vui lòng nhập tên đoàn khách du lịch.");
                txtGITName.Focus();
                return false;
            }
            else if (!InputChecker.isWord(gitName))
            {
                MessageBox.Show("Tên đoàn khách du lịch không hợp lệ.");
                txtGITName.Focus();
                return false;
            }
            return true;
        }

        public string generateGITID(string gitName, DateTime startDate, DateTime endDate)
        {
            string result;

            startDate = dtpStartDate.Value;
            endDate = dtpEndDate.Value;

            // to lower and remove spaces
            gitName = gitName.Trim().ToLower().Replace(" ", "");

            // remove vietnamese letter(s) in these strings
            gitName = RemoveVietNameseLetter.remove(gitName);

            result = gitName.ToUpper() + "-" +
                     startDate.Day.ToString("D2") +
                     startDate.Month.ToString("D2") +
                     startDate.Year.ToString("D2") + "-" +
                     endDate.Day.ToString("D2") +
                     endDate.Month.ToString("D2") +
                     endDate.Year.ToString("D2");

            return result;
        }

        #endregion
    }
}