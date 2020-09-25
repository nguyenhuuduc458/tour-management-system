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

namespace PhanLop.UI.TourUI
{
    public partial class TourUC : UserControl
    {
        public TourUC()
        {
            InitializeComponent();
            loadData();
        }

        // test datas
        private void loadData()
        {
            // for tour datagridview
            List<Tour> tourList = new List<Tour>();

            for (int i = 0; i < 50; i++)
            {
                Tour tour = new Tour();
                tour.Id = i + 1;
                tour.TourId = "TOUR" + (i + 1);
                tour.TourName = "test";
                tour.TourFeature = "test";
                tour.TourDep = "test";
                tour.TourDes = "test";
                tour.StartDate = DateTime.Now;
                tour.EndDate = DateTime.Now;
                tour.TourTypeId = "TOTY" + (i + 1);
                tourList.Add(tour);
            }
            bdsTour.DataSource = tourList;
            dtgTour.DataSource = bdsTour;

            // for tour price datagridview
            List<TourPrice> tourPriceList = new List<TourPrice>();
            for (int i = 0;i < 5; i++)
            {
                TourPrice tourPrice = new TourPrice();
                tourPrice.TourPriceId = i + 1;
                tourPrice.Price = new Random().Next(500000, 1000000);
                tourPrice.StartDate = DateTime.Now;
                tourPrice.EndDate = DateTime.Now;
                tourPriceList.Add(tourPrice);
            }
            bdsTourPrice.DataSource = tourPriceList;
            dtgTourPrice.DataSource = bdsTourPrice;

            // for location datagridview
            List<Location> locationList = new List<Location>();
            for (int i = 0; i < 10; i++)
            {
                Location location = new Location();
                location.Id = i + 1;
                location.LocationId = "LOCA" + i;
                location.LocationName = "test";
                locationList.Add(location);
            }
            bdsLocation.DataSource = locationList;
            dtgLocation.DataSource = bdsLocation;

            // select the first tab page of tab control
            tabControl.SelectedIndex = 0;
        }
    }
}
