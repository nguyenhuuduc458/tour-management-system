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
    public partial class TourUC : UserControl
    {
        #region SERVICE
        // Services
        private TourServices tourServices = TourServices.getInstance();
        private TourPriceServices tourPriceServices = TourPriceServices.getInstance();
        private TourTypeServices tourTypeServices = TourTypeServices.getInstance();
        private LocationServices locationServices = LocationServices.getInstance();
        private TourDetailServices tourDetailServices = TourDetailServices.getInstance();
        #endregion
        
        #region CUSTOM VARIABLES
        private string tourName;
        private string tourFeature;
        private string tourDep;
        private string tourDes;
        private string tourId;
        private string tourPriceId;
        private string tourPriceValue;
        private DateTime beginDate;
        private DateTime endDate;
        private string locationId;
        private string locationName;
        #endregion

        public TourUC()
        {
            InitializeComponent();
        }

        public void loadData()
        {
            // tour
            bdsTourModel.DataSource = tourServices.getModel();

            // tour type
            bdsTourType.DataSource = tourTypeServices.GetAll();

            // tour price
            bdsTourPrice.DataSource = tourPriceServices.GetAll();

            // location
            bdsLocation.DataSource = locationServices.GetAll();
        }

        private void TourUC_Load(object sender, EventArgs e)
        {
            loadData();
            tabControl.SelectedTab = tabPrice;
        }

        #region TOUR
        private void dtgTour_CurrentCellChanged(object sender, EventArgs e)
        {
            TourModel t = bdsTourModel.Current as TourModel;
            txtTourId.Text = t.TourId;

            cbTourTypeName.SelectedValue = t.TourTypeIdInt;
            cbTourTypeName.Text = t.TourTypeName;

            txtTourName.Text = t.TourName;
            txtTourFeature.Text = t.TourFeature;
            txtTourDep.Text = t.TourDep;
            txtTourDes.Text = t.TourDes;
            txtTourPriceIdTour.Text = t.TourPriceId.ToString();
            txtTourPriceTour.Text = FormatMoney.format(t.TourPrice);

            bdsTourDetailModel.DataSource = tourDetailServices.getTDByTourId(t.Id);
            dtgTourDetail.Refresh();
        }

        private void btnClearTour_Click(object sender, EventArgs e)
        {
            txtTourId.Text = "";
            txtTourName.Text = "";
            txtTourFeature.Text = "";
            txtTourDep.Text = "";
            txtTourDes.Text = "";
            txtTourPriceIdTour.Text = "";
            txtTourPriceTour.Text = "";
        }

        private void btnInsertTour_Click(object sender, EventArgs e)
        {
            // validate
            if (validateInputForTour())
            {
                // create Tour
                Tour tour = new Tour();
                string tourTypeId = cbTourTypeName.SelectedValue.ToString();

                // get generated tour id
                tourId = generateTourId(tourDep, tourDes, tourTypeId);
                tourId = tourId.Remove(tourId.Length - 2, 2);

                // insert first in database
                tour.TourId = tourId;
                tour.TourName = txtTourName.Text;
                tour.TourFeature = txtTourFeature.Text;
                tour.TourDep = txtTourDep.Text;
                tour.TourDes = txtTourDes.Text;
                tour.TourTypeId = Int32.Parse(tourTypeId);
                tour.TourPriceId = Int32.Parse(txtTourPriceIdTour.Text.ToString());

                tourServices.Insert(tour);

                // then get the lastest inserted row id
                int id = tour.Id;
                string tourTypeString = tourTypeServices.GetById(Int32.Parse(tourTypeId)).TourTypeId;
                tour.TourId = tourId + "-" + id + "-" + tourTypeString;    // combine the id with the previous tour id
                
                // and update
                tourServices.Update(tour);

                // reset
                bdsTourModel.DataSource = tourServices.getModel();
                dtgTour.Refresh();

                // set the datagridview to select the last row
                setSelectLastRow(dtgTour);

                MessageBox.Show("Tạo tour thành công!");
            }
        }

        private void btnUpdateTour_Click(object sender, EventArgs e)
        {
            // validate
            if (validateInputForTour())
            {
                // create Tour
                Tour tour = new Tour();
                TourModel model = bdsTourModel.Current as TourModel;
                string tourTypeId = cbTourTypeName.SelectedValue.ToString();
                
                // get generated tour id
                tourId = generateTourId(tourDep, tourDes, tourTypeId);
                tourId = tourId.Remove(tourId.Length - 2, 2);

                //tour.TourId = tourId;
                tour.Id = model.Id;
                tour.TourId = tourId;
                tour.TourName = txtTourName.Text;
                tour.TourFeature = txtTourFeature.Text;
                tour.TourDep = txtTourDep.Text;
                tour.TourDes = txtTourDes.Text;
                tour.TourTypeId = Int32.Parse(tourTypeId);
                tour.TourPriceId = Int32.Parse(txtTourPriceIdTour.Text.ToString());

                string tourTypeString = tourTypeServices.GetById(Int32.Parse(tourTypeId)).TourTypeId;
                tour.TourId = tourId + "-" + tour.Id + "-" + tourTypeString;

                tourServices.Update(tour);

                // reset
                bdsTourModel.DataSource = tourServices.getModel();
                dtgTour.Refresh();

                MessageBox.Show("Sửa thành công!");
            }
        }

        private void txtSearchTour_TextChanged(object sender, EventArgs e)
        {
            bdsTourModel.DataSource = tourServices.searchName(txtSearchTour.Text);
        }
        #endregion

        #region TOUR PRICE

        private void dtgTourPrice_CurrentCellChanged(object sender, EventArgs e)
        {
            TourPrice tourPrice = bdsTourPrice.Current as TourPrice;

            // map to tour's id and price
            txtTourPriceIdTour.Text = tourPrice.TourPriceId.ToString();
            txtTourPriceTour.Text = FormatMoney.format(tourPrice.Price);

            // map to tour price
            txtTourPriceId.Text = tourPrice.TourPriceId.ToString();
            txtTourPriceValue.Text = FormatMoney.format(tourPrice.Price);
            dtpBeginDateTourPrice.Value = tourPrice.StartDate;
            dtpEndDateTourPrice.Value = tourPrice.EndDate;
        }

        private void btnInsertTourPrice_Click(object sender, EventArgs e)
        {
            // validate
            if (validateInputForTourPrice())
            {
                // get data from form
                tourPriceValue = txtTourPriceValue.Text;
                beginDate = dtpBeginDateTourPrice.Value;
                endDate = dtpEndDateTourPrice.Value;

                // create tour price and insert
                TourPrice tourPrice = new TourPrice();
                tourPrice.Price = FormatMoney.moneyStringToNumber(tourPriceValue);
                tourPrice.StartDate = beginDate;
                tourPrice.EndDate = endDate;

                tourPriceServices.Insert(tourPrice);

                // reset
                bdsTourPrice.DataSource = tourPriceServices.GetAll();
                dtgTourPrice.Refresh();

                // set the datagridview to select the last row
                setSelectLastRow(dtgTourPrice);

                MessageBox.Show("Thêm giá tour thành công!");
            }
        }

        private void btnUpdateTourPrice_Click(object sender, EventArgs e)
        {
            if (validateInputForTourPrice())
            {
                // get data from form
                tourPriceId = txtTourPriceId.Text;
                tourPriceValue = txtTourPriceValue.Text;
                beginDate = dtpBeginDateTourPrice.Value;
                endDate = dtpEndDateTourPrice.Value;

                // update tour price
                TourPrice tourPrice = new TourPrice();
                tourPrice.Price = FormatMoney.moneyStringToNumber(tourPriceValue);
                tourPrice.TourPriceId = Int32.Parse(tourPriceId);
                tourPrice.StartDate = beginDate;
                tourPrice.EndDate = endDate;

                tourPriceServices.Update(tourPrice);

                // reset
                dtgTourPrice.Refresh();

                MessageBox.Show("Sửa thành công!");
            }

        }
 
        private void btnClearTourPrice_Click(object sender, EventArgs e)
        {
            txtTourPriceId.Text = "";
            txtTourPriceTour.Text = "";
            txtTourPriceTour.Focus();
        }
        
        #endregion

        #region LOCATION

        private void dtgLocation_CurrentCellChanged(object sender, EventArgs e)
        {
            Location location = bdsLocation.Current as Location;
            if(location != null)
            {
                txtLocationId.Text = location.LocationId;
                txtLocationName.Text = location.LocationName;
            }
            else
            {
                txtLocationId.Text = "";
                txtLocationName.Text = "";
            }
           
        }

        private void btnInsertLocationOrderNumber_Click(object sender, EventArgs e)
        {
            addToDTGVTourDetail();
        }


        private void btnDeleteLocationOrderNumber_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dtgTourDetail.SelectedRows)
            {
                dtgTourDetail.Rows.Remove(row);
            }
        }

        private void btnSaveLocationOrderNumber_Click(object sender, EventArgs e)
        {
            TourModel tm = bdsTourModel.Current as TourModel;
            var old = tourDetailServices.getTDByTourId(tm.Id);
            
            //delete all tourdetail in db
            foreach (TourDetailModel t in old)
            {
                TourDetail td = tourDetailServices.GetById(t.Id);
                tourDetailServices.Delete(td);   
            }

            //insert 
            if (dtgTourDetail.Rows != null)
            {
                foreach (DataGridViewRow r in dtgTourDetail.Rows)
                {
                    TourDetail t = new TourDetail();
                    t.LocationId = Int32.Parse(r.Cells[3].Value.ToString());
                    t.OrderNumber = Byte.Parse(r.Cells[2].Value.ToString());
                    t.TourId = tm.Id;
                    tourDetailServices.Insert(t);
                }
                MessageBox.Show("Lưu thành công!");
            }
        }

        private void btnInsertLocation_Click(object sender, EventArgs e)
        {
            if (validateInputForLocation())
            {
                if (locationServices.isLocationIdExist(txtLocationId.Text))
                {
                    MessageBox.Show("Mã địa điểm đã tồn tại.");
                }
                else
                {
                    Location location = new Location();
                    location.LocationId = txtLocationId.Text;
                    location.LocationName = txtLocationName.Text;

                    locationServices.Insert(location);

                    // reset
                    bdsLocation.DataSource = locationServices.GetAll();
                    dtgLocation.Refresh();

                    MessageBox.Show("Thêm địa điểm thành công");
                }
            }
        }

        private void btnUpdateLocation_Click(object sender, EventArgs e)
        {

            if (validateInputForLocation())
            {
                if (locationServices.isLocationIdExist(txtLocationId.Text))
                {
                    MessageBox.Show("Mã địa điểm đã tồn tại.");
                }
                else
                {
                    Location row = bdsLocation.Current as Location;

                    row.LocationId = txtLocationId.Text;
                    row.LocationName = txtLocationName.Text;

                    locationServices.Update(row);

                    bdsLocation.DataSource = locationServices.GetAll();
                    
                    setSelectLastRow(dtgLocation);

                    MessageBox.Show("Sửa địa điểm thành công");
                }
            }
        }

        private void btnClearLocation_Click(object sender, EventArgs e)
        {
            txtLocationId.Text ="";
            txtLocationName.Text = "";
            txtLocationId.Focus();
        }

        private void txtSearchLocationName_TextChanged(object sender, EventArgs e)
        {
            bdsLocation.DataSource = locationServices.searchName(txtSearchLocationName.Text);
        }

        #endregion

        #region OTHER FUNCTIONS

        private bool validateInputForTour()
        {
            tourName = txtTourName.Text;
            tourFeature = txtTourFeature.Text;
            tourDep = txtTourDep.Text;
            tourDes = txtTourDes.Text;
            DateTime now = DateTime.Now;
            
            DateTime start = DateTime.ParseExact(dtpBeginDateTourPrice.Text, "dd-MM-yyyy HH:mm", null);
            DateTime end = DateTime.ParseExact(dtpEndDateTourPrice.Text, "dd-MM-yyyy HH:mm", null);

            if (String.IsNullOrEmpty(tourName) || String.IsNullOrEmpty(tourDep) || 
                String.IsNullOrEmpty(tourDes))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin cho tour.");
                return false;
            }
            else if (!InputChecker.isWord(tourDep))
            {
                MessageBox.Show("Điểm khởi hành của tour không hợp lệ.");
                txtTourDep.Focus();
                return false;
            }
            else if (!InputChecker.isWord(tourDes))
            {
                MessageBox.Show("Điểm đến của tour không hợp lệ.");
                txtTourDes.Focus();
                return false;
            }
            else if (now > end)
            {
                MessageBox.Show("Thời gian áp dụng giá tour đã hết hạn, vui lòng chọn lại.");
                return false;
            }

            return true;
        }

        private bool validateInputForTourPrice()
        {
            tourPriceValue = txtTourPriceValue.Text;

            DateTime start = DateTime.ParseExact(dtpBeginDateTourPrice.Text, "dd-MM-yyyy HH:mm", null);
            DateTime end = DateTime.ParseExact(dtpEndDateTourPrice.Text, "dd-MM-yyyy HH:mm", null);

            if (String.IsNullOrEmpty(tourPriceValue))
            {
                MessageBox.Show("Vui lòng nhập giá tour.");
                txtTourPriceValue.Focus();
                return false;
            }
            else if (!InputChecker.isMoney(tourPriceValue))
            {
                MessageBox.Show("Giá tour không hợp lệ.");
                txtTourPriceValue.Focus();
                return false;
            }
            else if (end < start)
            {
                MessageBox.Show("Thời gian kết thúc nhỏ hơn thời gian bắt đầu.");
                return false;
            }

            return true;
        }

        private bool validateInputForLocation()
        {
            locationName = txtLocationName.Text;
            locationId = txtLocationId.Text;

            if (String.IsNullOrEmpty(locationId) || String.IsNullOrEmpty(locationName))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin cho địa điểm.");
                return false;
            }

            return true;
        }

        private void setSelectLastRow(DataGridView dtg)
        {
            // get position of the last row
            int totalRows = dtg.RowCount;
            int lastIndex = totalRows - 1;

            if (totalRows == 0 || lastIndex < 0)
                return;

            if (dtg.Equals(dtgTour))
            {
               dtgTour.ClearSelection();
               dtgTour.Rows[lastIndex].Selected = true;
            }
            else if (dtg.Equals(dtgTourPrice))
            {
                dtgTourPrice.ClearSelection();
                dtgTourPrice.Rows[lastIndex].Selected = true;
            }
            else
            {
                dtgLocation.ClearSelection();
                dtgLocation.Rows[lastIndex].Selected = true;
            }
        }

        private string generateTourId(string tourDep, string tourDes, string tourTypeId)
        {
            string result;

            // to lower and remove spaces
            tourDep = tourDep.Trim().ToLower().Replace(" ", "");
            tourDes = tourDes.Trim().ToLower().Replace(" ", "");

            // remove vietnamese letter(s) in these strings
            tourDep = RemoveVietNameseLetter.remove(tourDep);
            tourDes = RemoveVietNameseLetter.remove(tourDes);

            result = tourDep.ToUpper() + "-" + tourDes.ToUpper() + "-" + tourTypeId;

            return result;
        }

        private bool isExistLocation(string locationId)
        {
            foreach (DataGridViewRow row in dtgTourDetail.Rows)
                if (row.Cells[3].Value.ToString() == locationId)
                    return true;
            return false;
        }

        private void addToDTGVTourDetail()
        {
            List<TourDetailModel> list = new List<TourDetailModel>();
            byte i = 0;
            if (bdsTourDetailModel.Count != 0)
            {
                i = Byte.Parse(bdsTourDetailModel.Count.ToString());
            }
            // create list model from selected row in dtgLocation
            foreach (DataGridViewRow r in dtgLocation.SelectedRows)
            {
                TourDetailModel t = new TourDetailModel();
                t.LocationId = r.Cells[0].Value.ToString();
                t.LocationName = r.Cells[2].Value.ToString();
                t.TourId = txtTourId.ToString();
                i++;
                t.OrderNumber = i;
                list.Add(t);
            }

            // add list to dgv
            foreach (TourDetailModel t in list)
            {
                if (!isExistLocation(t.LocationId))
                {
                    bdsTourDetailModel.Add(t);
                    dtgTourDetail.Refresh();
                }
            }
        }
        #endregion

        private void txtTourPriceIdTour_TextChanged(object sender, EventArgs e)
        {
            int tourPriceId = Int32.Parse(txtTourPriceIdTour.Text);
            dtgTourPrice.ClearSelection();
            foreach(DataGridViewRow r in dtgTourPrice.Rows)
            {
                if(Int32.Parse(r.Cells[0].Value.ToString()) == tourPriceId )
                {
                    dtgTourPrice.Rows[r.Index].Selected = true;
                    break;
                }
            }
        }
    }
}
