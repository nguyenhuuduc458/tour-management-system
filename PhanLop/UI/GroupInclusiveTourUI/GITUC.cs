using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS.Services;
using DTO;
using Utils;
using DTO.Models;

namespace PhanLop.UI.GroupInclusiveTourUI
{
    public partial class GITUC : UserControl
    {        
        // services
        GroupInclusiveTourServices groupInclusiveTourServices = GroupInclusiveTourServices.getInstance();
        CustomerServices customerServices = CustomerServices.getInstance();
        GITDetailServices gitDetailServices = GITDetailServices.getInstance();
        TourServices tourServices = TourServices.getInstance();
        GITTypeServices gitTypeServices = GITTypeServices.getInstance();

        #region CUSTOM VARIABLES
        private string tourId;
        private string gitName;
        public static int TourIdInt { get; set; }
        public static string TourIdString { get; set; }
        #endregion

        public GITUC()
        {
            InitializeComponent();
        }

        private void GITUC_Load(object sender, EventArgs e)
        {
            loadData();
        }

        public void loadData()
        {
            bdsGITModel.DataSource = groupInclusiveTourServices.getModel();
            
            bdsCustomer.DataSource = customerServices.GetAll();

            bdsTourModel.DataSource = tourServices.GetAll();
            cbTourId.DataSource = bdsTourModel;

            bdsGITType.DataSource = gitTypeServices.GetAll();
            cbGITTypeId.DataSource = bdsGITType;
        }

        #region GIT

        private void dtgGIT_CurrentCellChanged(object sender, EventArgs e)
        {
            GITModel groupInclusiveTour = bdsGITModel.Current as GITModel;

            if (groupInclusiveTour != null)
            {
                txtGITId.Text = groupInclusiveTour.GITId;
                txtGITName.Text = groupInclusiveTour.GITName;
                string tourId = groupInclusiveTour.TourIdName;
                cbTourId.SelectedValue = tourServices.GetIdFromTourId(tourId);
                dtpStartDate.Value = groupInclusiveTour.StartDate;
                dtpEndDate.Value = groupInclusiveTour.EndDate;

                // load customers from GITID
                bdsGITDetail.DataSource = gitDetailServices.getCustomerIDfromGITID(groupInclusiveTour.Id);
            }

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int tourIdInt = Int32.Parse(cbTourId.SelectedValue.ToString());

            if (validateInputForGIT())
            {
                GroupInclusiveTour addGIT = new GroupInclusiveTour();

                addGIT.TourId = tourIdInt;
                addGIT.GITName = txtGITName.Text;
                addGIT.StartDate = dtpStartDate.Value;
                addGIT.EndDate = dtpEndDate.Value;
                addGIT.GITId = generateGITID(addGIT.GITName,
                                             addGIT.StartDate,
                                             addGIT.EndDate);
                addGIT.GITTypeId = gitTypeServices.GetIdFromName(cbGITTypeId.SelectedValue.ToString());
                // check if exists inserted GIT in database
                if (groupInclusiveTourServices.isGITIDExist(addGIT.GITId))
                {
                    MessageBox.Show("Đoàn khách du lịch đã tồn tại, vui lòng kiểm tra lại hoặc đổi tên đoàn mới.");
                    return;
                }
                //check tour date
                TourPrice tourPrice = tourServices.GetById(addGIT.TourId).TourPrice;
                int resStart = DateTime.Compare(addGIT.StartDate, tourPrice.StartDate);
                int resEnd = DateTime.Compare(addGIT.EndDate, tourPrice.EndDate);
                int resErr = DateTime.Compare(addGIT.StartDate, addGIT.EndDate);
                if (resErr>0)
                {
                    MessageBox.Show("Thời gian bắt đầu sớm hơn so với thời gian kết thúc, vui lòng kiểm tra lại!");
                    return;
                }
                if (resStart<0)
                {
                    MessageBox.Show("Thời gian bắt đầu sớm hơn so với giá tour áp dụng, vui lòng kiểm tra lại!");
                    return;
                }
                if (resEnd>0)
                {
                    MessageBox.Show("Thời gian kết thúc trễ hơn so với giá tour áp dụng, vui lòng kiểm tra lại!");
                    return;
                }
                groupInclusiveTourServices.Insert(addGIT);

                // reset
                bdsGITModel.DataSource = groupInclusiveTourServices.getModel();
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
            int tourIdInt = Int32.Parse(cbTourId.SelectedValue.ToString());

            if (groupInclusiveTourServices.isGITIDExist(txtGITId.Text))
            {
                if (validateInputForGIT())
                {
                    GITModel model = bdsGITModel.Current as GITModel;
                    GroupInclusiveTour updateGIT = new GroupInclusiveTour();
                    updateGIT.GITId = model.GITId;
                    if (!updateGIT.GITId.Equals(txtGITId.Text))
                    {
                        MessageBox.Show("Sai mã đoàn so với dòng được chọn.");
                        return;
                    }
                    else
                    {
                        updateGIT.Id = model.Id;
                        updateGIT.GITName = txtGITName.Text;
                        updateGIT.TourId = tourIdInt;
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
                        updateGIT.GITTypeId = gitTypeServices.GetIdFromName(cbGITTypeId.SelectedValue.ToString());
                        // reset
                        groupInclusiveTourServices.Update(updateGIT);
                        bdsGITModel.DataSource = groupInclusiveTourServices.getModel();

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
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }
        private void btnSelectTour_Click(object sender, EventArgs e)
        {
            int tourIdInt = Int32.Parse(cbTourId.SelectedValue.ToString());
            SelectTourFRM selectTourFRM = new SelectTourFRM(this, tourIdInt);
            selectTourFRM.Show();
        }

        private void txtSearchGIT_TextChanged(object sender, EventArgs e)
        {
            bdsGITModel.DataSource = groupInclusiveTourServices.SearchModelByName(txtSearchGIT.Text);
            dtgGIT.Refresh();
        }

        private void cbShowGIT_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        #endregion

        #region CUSTOMER
        private void txtSearchCustomer_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchCustomer.Text == "")
                bdsCustomer.DataSource = customerServices.GetAll();
            else
            bdsCustomer.DataSource = customerServices.searchByName(txtSearchCustomer.Text);
            dtgCustomer.Refresh();
        }

        private void cbShowCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        #endregion

        #region GIT DETAIL

        private void txtSearchGITDetail_TextChanged(object sender, EventArgs e)
        {
            GITModel git = bdsGITModel.Current as GITModel;
            bdsGITDetail.DataSource = gitDetailServices.searchCustomerIDfromGITID(git.Id, txtSearchGITDetail.Text);
        }

        private void cbShowGITDetail_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void btnInsertGITDetail_Click(object sender, EventArgs e)
        {
            // Customer customer = bdsCustomer.Current as Customer;
            // GITModel git = bdsGITModel.Current as GITModel;
            // if (customer != null && git !=null && !gitDetailServices.isExists(git.Id,customer.Id))
            // { 
            //     GITDetail gitDetail = new GITDetail();
            //     gitDetail.CustomerId = customer.Id;
            //     gitDetail.GITId = git.Id;
            //     gitDetail.Note = "";
            //     gitDetailServices.Insert(gitDetail);
            //     bdsGITDetail.DataSource = gitDetailServices.getCustomerIDfromGITID(git.Id);
            //     dtgGIT.Refresh();
            //     MessageBox.Show("Thêm khách vào đoàn thành công.");
            //Customer customer = bdsCustomer.Current as Customer;
            GITModel git = bdsGITModel.Current as GITModel;
            foreach (DataGridViewRow r in dtgCustomer.SelectedRows)
            {
                //Customer customer = r as Customer;
                if (r != null && git != null && !gitDetailServices.isExists(git.Id, Int32.Parse(r.Cells[0].Value.ToString())))
                {
                    GITDetail gitDetail = new GITDetail();
                    gitDetail.CustomerId = Int32.Parse(r.Cells[0].Value.ToString());
                    gitDetail.GITId = git.Id;
                    gitDetail.Note = "";
                    gitDetailServices.Insert(gitDetail);
                    
                }
            }
            bdsGITDetail.DataSource = gitDetailServices.getCustomerIDfromGITID(git.Id);
            dtgGIT.Refresh();
            MessageBox.Show("Thêm khách vào đoàn thành công.");

        }

        private void btnDeleteGITDetail_Click(object sender, EventArgs e)
        {
            GITDetailModel gitDetailModel = bdsGITDetail.Current as GITDetailModel;
            if (gitDetailModel != null)
            {
                GITDetail gitDetail = gitDetailServices.GetById(gitDetailModel.Id);
                gitDetailServices.Delete(gitDetail);
                MessageBox.Show("Xóa khách trong đoàn thành công.");
                GITModel git = bdsGITModel.Current as GITModel;
                bdsGITDetail.DataSource = gitDetailServices.getCustomerIDfromGITID(git.Id);
            }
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
                     startDate.Day.ToString("D2") + "/" +
                     startDate.Month.ToString("D2") + "/" +
                     startDate.Year.ToString("D2") + "-" +
                     endDate.Day.ToString("D2") + "/" +
                     endDate.Month.ToString("D2") + "/" +
                     endDate.Year.ToString("D2");

            return result;
        }

        public void setTourId(int tourIdInt)
        {
            cbTourId.SelectedValue = tourIdInt;
        }

        #endregion

    }
}
