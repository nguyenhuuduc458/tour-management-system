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
            //cbTourTypeIdTour.SelectedIndex = 0;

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
            txtTourName.Text = t.TourName;
            txtTourId.Text = t.TourId;
            cbTourTypeIdTour.SelectedValue = t.TourTypeId;
            txtTourDep.Text = t.TourDep;
            txtTourDes.Text = t.TourDes;
            txtTourFeature.Text = t.TourFeature;
            txtTourPriceId.Text = t.TourPriceId.ToString();
            txtTourPriceTour.Text = String.Format("{0:0,0.0}", t.TourPrice);
        }

        bool checkTextBoxForTour()
        {
            if (String.IsNullOrEmpty(txtTourId.Text)) { 
                MessageBox.Show("Vui lòng nhập mã tour");
                txtTourId.Focus();
                return false;
            }
            else if (String.IsNullOrEmpty(txtTourTypeTour.Text)){
                MessageBox.Show("Vui lòng nhập hình thức tour");
                txtTourTypeTour.Focus();
                return false;
            }
            else if (String.IsNullOrEmpty(txtTourName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên tour");
                txtTourName.Focus();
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
            else if (String.IsNullOrEmpty(txtTourPriceIdTour.Text))
            {
                MessageBox.Show("Vui lòng chọn giá tour");
                return false;
            }
            else if (String.IsNullOrEmpty(txtTourPriceTour.Text))
            {
                MessageBox.Show("Vui lòng chọn giá tour");
                return false;
            }

            return true;
                
        }

        bool checkLbTourDetail()
        {
            if(lbTourDetail.Items.Count > 0)
            return true;
            return false;
        }

        private void btnInsertTour_Click(object sender, EventArgs e)
        {

            //Valid form
            //check lbTourDetail
            if(checkTextBoxForTour() && checkLbTourDetail())
            {
                //Create Tour
                Tour tour = new Tour();
                tour.TourId = txtTourId.Text.ToString();
                tour.TourName = txtTourName.Text.ToString();
                tour.TourFeature = txtTourFeature.Text.ToString();
                tour.TourDep = txtTourDep.Text.ToString();
                tour.TourDes = txtTourDes.Text.ToString();
                tour.TourTypeId = cbTourTypeIdTour.SelectedValue.ToString();
                tour.TourPriceId = Int32.Parse(txtTourPriceIdTour.Text.ToString());

                tourServices.Insert(tour);

                //Create Tour Detail
                for(int i=0;i< lbTourDetail.Items.Count; i++ )
                {
                    TourDetail tourDetail = new TourDetail();
                    tourDetail.TourId = txtTourId.Text.ToString();
                    tourDetail.LocationId = lbTourDetail.Items[0].ToString();
                    tourDetail.OrderNumber = (byte)(i + 1);
                    tourDetailServices.Insert(tourDetail);
                }

                //tourServices.Complete();
                MessageBox.Show("Tạo tour thành công");
            }
            else
            {
                MessageBox.Show("Lỗi");

            }

            //dtgTour.ClearSelection();
            bdsTourModel.DataSource = tourServices.getModel();

        }


        private void dtgTourPrice_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int priceId = Int32.Parse(dtgTourPrice.CurrentRow.Cells[0].Value.ToString());
            double price = Double.Parse(dtgTourPrice.CurrentRow.Cells[1].Value.ToString());

            txtTourPriceIdTour.Text = priceId.ToString();
            txtTourPriceTour.Text = price.ToString();

            txtTourPriceId.Text = priceId.ToString();
            txtTourPriceValue.Text = price.ToString();
        }

        private void dtgLocation_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtLocaionId.Text = dtgLocation.CurrentRow.Cells[1].Value.ToString();
            txtLocationName.Text = dtgLocation.CurrentRow.Cells[2].Value.ToString();
        }

        private void btnInsertLocationOrderNumber_Click(object sender, EventArgs e)
        {
            if(dtgLocation.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dtgLocation.SelectedRows)
                {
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

        private void cbTourTypeIdTour_SelectedValueChanged(object sender, EventArgs e)
        {
            
            if(cbTourTypeIdTour.SelectedValue != null)
            {
                string id = cbTourTypeIdTour.SelectedValue.ToString();
                if (id != null)
                {
                    TourType tourType = tourTypeServices.GetById(id);
                    txtTourTypeTour.Text = tourType.TourTypeName;
                }
            }
            
        }

        private void cbTourShow_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void cbTourShow_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbTourShow.SelectedIndex.ToString() != null ) {
                int index = cbTourShow.SelectedIndex;
                MessageBox.Show(cbTourShow.Items[index].ToString());
                bdsTourModel.DataSource = tourServices.getModel().Take(Int32.Parse(cbTourShow.Items[index].ToString()));
            }
                
            
            //int limit = cbTourShow.SelectedValue;
            //{
            //    bdsTourModel.DataSource = tourServices.getModel().Take(limit);
            //    MessageBox.Show("5 value");
            //}
        }
    }
}
