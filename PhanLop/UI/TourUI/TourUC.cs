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
    public partial class TourUC : UserControl
    {
        //Services
        TourServices tourServices = TourServices.getInstance();
        TourPriceServices tourPriceServices = TourPriceServices.getInstance();
        TourTypeServices tourTypeServices = TourTypeServices.getInstance();
        LocationServices locationServices = LocationServices.getInstance();
        TourDetailServices tourDetailServices = TourDetailServices.getInstance();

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

            //tour price
            bdsTourPrice.DataSource = tourPriceServices.GetAll().ToList();

            //location
            bdsLocation.DataSource = locationServices.GetAll();
        }

        private void TourUC_Load(object sender, EventArgs e)
        {
            loadData();
            tabControl.SelectedTab = tabPrice;
        }

        //===============TOUR==================

        private void dtgTour_CurrentCellChanged(object sender, EventArgs e)
        {
            TourModel t = bdsTourModel.Current as TourModel;
            txtTourId.Text = t.TourId;
            txtTourTypeId.Text = t.TourTypeId;
            cbTourTypeName.SelectedValue = t.TourTypeId;
            txtTourName.Text = t.TourName;
            txtTourFeature.Text = t.TourFeature;
            txtTourDep.Text = t.TourDep;
            txtTourDes.Text = t.TourDes;
            txtTourPriceId.Text = t.TourPriceId.ToString();
            txtTourPriceTour.Text = formatMoney(t.TourPrice);
        }

        private void btnClearTour_Click(object sender, EventArgs e)
        {
            txtTourId.Text = "";
            txtTourTypeId.Text = "";
            txtTourName.Text = "";
            txtTourFeature.Text = "";
            txtTourDep.Text = "";
            txtTourDes.Text = "";
            txtTourPriceIdTour.Text = "";
            txtTourId.Focus();   
        }

        private bool checkTextBoxForTour()
        {
            if (String.IsNullOrEmpty(txtTourId.Text))
            {
                MessageBox.Show("Vui lòng nhập mã tour");
                txtTourId.Focus();
                return false;
            }
            else if (String.IsNullOrEmpty(txtTourName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên tour");
                txtTourName.Focus();
                return false;
            }
            else if (String.IsNullOrEmpty(txtTourFeature.Text))
            {
                MessageBox.Show("Vui lòng nhập đặc điểm tour");
                txtTourFeature.Focus();
                return false;
            }
            else if (String.IsNullOrEmpty(txtTourDep.Text))
            {
                MessageBox.Show("Vui lòng nhập điểm khởi hành");
                txtTourDep.Focus();
                return false;
            }
            else if (String.IsNullOrEmpty(txtTourDes.Text))
            {
                MessageBox.Show("Vui lòng nhập điểm đến");
                txtTourDes.Focus();
                return false;
            }

            return true;
        }

        private bool checkLbTourDetail()
        {
            if (lbTourDetail.Items.Count > 0)
                return true;
            return false;
        }

        private void btnInsertTour_Click(object sender, EventArgs e)
        {

            //Valid form

            //check lbTourDetail
            if (checkTextBoxForTour() && checkLbTourDetail())
            {
                //Create Tour
                Tour tour = new Tour();
                tour.TourId = txtTourId.Text;
                tour.TourName = txtTourName.Text;
                tour.TourFeature = txtTourFeature.Text;
                tour.TourDep = txtTourDep.Text;
                tour.TourDes = txtTourDes.Text;
                tour.TourTypeId = txtTourTypeId.Text;
                tour.TourPriceId = Int32.Parse(txtTourPriceIdTour.Text.ToString());

                tourServices.Insert(tour);

                //Create Tour Detail
                for (int i= lbTourDetail.Items.Count -1;i>=0;i--)
                {
                    TourDetail tourDetail = new TourDetail();
                    //MessageBox.Show(item.);
                    //MessageBox.Show(lbTourDetail.GetItemValue(item));
                    MessageBox.Show(lbTourDetail.Items[i].ToString());
                    tourDetail.TourId = lbTourDetail.Items[i].ToString();

                    //tourDetail.LocationId = Int32.Parse(lbTourDetail.Item[0]);
                    //tourDetail.OrderNumber = (byte)(i + 1);

                    tourDetailServices.Insert(tourDetail);
                }

                MessageBox.Show("Tạo tour thành công");

                bdsTourModel.DataSource = tourServices.getModel();

                // set the datagridview selects the last row
                int totalRows = dtgTour.RowCount;
                int lastIndex = totalRows - 1;
                dtgTour.Rows[lastIndex].Selected = true;
            }
            else
            {
                MessageBox.Show("Lỗi");

            }
        }

        private void dtgTourPrice_CurrentCellChanged(object sender, EventArgs e)
        {
            TourPrice tourPrice = bdsTourPrice.Current as TourPrice;

            //Map to TourForm

            txtTourPriceIdTour.Text = tourPrice.TourPriceId.ToString();
            txtTourPriceTour.Text = formatMoney(tourPrice.Price);

            //Map to TourPriceForm
            txtTourPriceId.Text = tourPrice.TourPriceId.ToString();
            txtTourPriceValue.Text = formatMoney(tourPrice.Price);
            dtpBeginDateTourPrice.Value = tourPrice.StartDate;
            dtpEndDateTourPrice.Value = tourPrice.EndDate;
        }

        private void dtgLocation_CurrentCellChanged(object sender, EventArgs e)
        {
            Location location = bdsLocation.Current as Location;
            txtLocationId.Text = location.LocationId;
            txtLocationName.Text = location.LocationName;
        }

        private void btnInsertLocationOrderNumber_Click(object sender, EventArgs e)
        {
            lbTourDetail.DisplayMember = "LocationName";
            lbTourDetail.ValueMember = "Id";
            if (dtgLocation.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dtgLocation.SelectedRows)
                {
                    //===============================!!!!!!!!!!!!!!! tạm thời để lb hiện giá trị là mã
                    Location location =(Location)row.DataBoundItem;
                    lbTourDetail.Items.Add(location.Id);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn địa điểm");
            }
        }


        private void btnDeleteLocationOrderNumber_Click(object sender, EventArgs e)
        {
            ListBox.SelectedObjectCollection selectedItems = new ListBox.SelectedObjectCollection(lbTourDetail);
            selectedItems = lbTourDetail.SelectedItems;

            if (lbTourDetail.SelectedItems.Count > 0)
            {
                for (int i = lbTourDetail.SelectedItems.Count - 1; i >= 0; i--)
                    lbTourDetail.Items.Remove(selectedItems[i]);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn địa điểm");
            }
        }

        private void cbTourShow_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTourShow.SelectedIndex.ToString() != null)
            {
                int index = cbTourShow.SelectedIndex;
                //MessageBox.Show(cbTourShow.Items[index].ToString());
                int rows = Int32.Parse(cbTourShow.Items[index].ToString());
                bdsTourModel.DataSource = tourServices.getModel().Take(rows);
            }
        }

        private void cbTourTypeName_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cbTourTypeName.SelectedValue != null)
            {
                string tourTypeId = cbTourTypeName.SelectedValue.ToString();
                txtTourTypeId.Text = tourTypeId;
            }
        }
        //=================== TOUR PRICE =====================
        private bool isNumeric(string value)
        {
            bool result = Regex.IsMatch(value, @"^\d+$");
            if (result == true)
            {
                return true;
            }
            MessageBox.Show("Giá trị sai dữ liệu");
            return false;
        }

        private bool checkTextBoxForTourPrice()
        {
            if (String.IsNullOrEmpty(txtTourPriceValue.Text))
            {
                MessageBox.Show("Vui lòng nhập giá tour");
                return false;
            }
            return true;
        }

        private void btnInsertTourPrice_Click(object sender, EventArgs e)
        {
            //valid from tour price
            if (checkTextBoxForTourPrice() && isNumeric(txtTourPriceValue.Text))
            {
                //Get data from form
                string price = txtTourPriceValue.Text;
                string beginDate = dtpBeginDateTourPrice.Text;
                string endDate = dtpEndDateTourPrice.Text;

                //create tour price and insert
                TourPrice tourPrice = new TourPrice();
                tourPrice.Price = Double.Parse(txtTourPriceValue.Text);
                tourPrice.StartDate = DateTime.Parse(beginDate);
                tourPrice.EndDate = DateTime.Parse(endDate);

                tourPriceServices.Insert(tourPrice);

                MessageBox.Show("Thành công!");

                dtgTourPrice.Refresh();
            }
        }

        private void btnUpdateTourPrice_Click(object sender, EventArgs e)
        {
            if (checkTextBoxForTourPrice() && isNumeric(txtTourPriceValue.Text))
            {
                TourPrice tourPrice = new TourPrice();
                tourPrice.Price = Double.Parse(txtTourPriceValue.Text);
                tourPrice.TourPriceId = Int32.Parse(txtTourPriceId.Text);
                tourPrice.StartDate = DateTime.Parse(dtpBeginDateTourPrice.Text);
                tourPrice.EndDate = DateTime.Parse(dtpEndDateTourPrice.Text);

                tourPriceServices.Update(tourPrice);
                MessageBox.Show("Sửa thành công");

                dtgTourPrice.Refresh();

            }

        }
        private void btnClearTourPrice_Click(object sender, EventArgs e)
        {
            txtTourPriceId.Text = "";
            txtTourPriceTour.Text = "";
            txtTourPriceTour.Focus();
        }

        //====================LOCATION====================

        private bool checkTextBoxForLocation()
        {
            if (String.IsNullOrEmpty(txtLocationName.Text))
            {
                MessageBox.Show("Vui lòng nhập địa điểm");
                return false;
            }
            else if (String.IsNullOrEmpty(txtLocationId.Text))
            {
                MessageBox.Show("Vui lòng nhập mã địa điểm");
                return false;
            }
            return true;
        }

        private void btnInsertLocation_Click(object sender, EventArgs e)
        {
            if (checkTextBoxForLocation())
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

                    //dtgLocation.DataSource = locationServices.GetAll();
                    bdsLocation.DataSource = locationServices.GetAll();

                    MessageBox.Show("Thêm địa điểm thành công");
                }
            }
        }

        private void btnUpdateLocation_Click(object sender, EventArgs e)
        {

            if (checkTextBoxForLocation() && !locationServices.isLocationIdExist(txtLocationId.Text))
            {
                if (locationServices.isLocationIdExist(txtLocationId.Text))
                {
                    MessageBox.Show("Mã địa điểm đã tồn tại.");
                }
                else
                {
                    Location row = bdsLocation.Current as Location;
                    Location location = new Location();

                    row.LocationId = txtLocationId.Text;
                    row.LocationName = txtLocationName.Text;

                    locationServices.Update(row);

                    bdsLocation.DataSource = locationServices.GetAll();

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

        private string formatMoney(double money)
        {
            return String.Format("{0:0,0}", money);
        }
        
    }
}
