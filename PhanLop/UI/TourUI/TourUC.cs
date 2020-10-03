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
            bdsTourPrice.DataSource = tourPriceServices.GetAll();

            //location
            bdsLocation.DataSource = locationServices.GetAll();
        }

        private void TourUC_Load(object sender, EventArgs e)
        {
            loadData();
        }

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
            txtTourPriceTour.Text = String.Format("{0:0,0}", t.TourPrice);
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
                for(int i = 0;i < lbTourDetail.Items.Count; i++)
                {
                    TourDetail tourDetail = new TourDetail();
                    tourDetail.TourId = txtTourId.Text;
                    tourDetail.LocationId = lbTourDetail.Items[0].ToString();
                    tourDetail.OrderNumber = (byte)(i + 1);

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
            txtTourPriceId.Text = tourPrice.TourPriceId.ToString();
            txtTourPriceValue.Text = tourPrice.Price.ToString();

            txtTourPriceIdTour.Text = tourPrice.TourPriceId.ToString();
            txtTourPriceTour.Text = String.Format("{0:0,0}", tourPrice.Price.ToString());
        }

        private void dtgLocation_CurrentCellChanged(object sender, EventArgs e)
        {
            Location location = bdsLocation.Current as Location;
            txtLocaionId.Text = location.LocationId;
            txtLocationName.Text = location.LocationName;
        }

        private void btnInsertLocationOrderNumber_Click(object sender, EventArgs e)
        {
            if(dtgLocation.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dtgLocation.SelectedRows)
                {
                    // add location name
                    lbTourDetail.Items.Add(row.Cells[1].Value.ToString());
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
            if(cbTourShow.SelectedIndex.ToString() != null )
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

    }
}
