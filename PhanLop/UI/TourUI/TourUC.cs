//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Drawing;
//using System.Data;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using DTO;

//namespace PhanLop.UI.TourUI
//{
//    public partial class TourUC : UserControl
//    {
//        public TourUC()
//        {
//            InitializeComponent();
//            loadData();
//        }

//        // test datas
//        private void loadData()
//        {
//            List<Tour> tourList = new List<Tour>();

//            for (int i = 0; i < 50; i++)
//            {
//                Tour tour = new Tour();
//                tour.Id = i + 1;
//                tour.TourId = "TOUR" + (i + 1);
//                tour.TourName = "test";
//                tour.TourFeature = "test";
//                tour.TourDep = "test";
//                tour.TourDes = "test";
//                tour.StartDate = DateTime.Now;
//                tour.EndDate = DateTime.Now;
//                tour.TourTypeId = "TOTY" + (i + 1);
//                tourList.Add(tour);
//            }

//            bdsTour.DataSource = tourList;
//            dtgTour.DataSource = bdsTour;
//        }
//    }
//}
