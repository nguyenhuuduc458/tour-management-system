using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Models.Statistical
{
    public class TourStatisticalModel
    {
        public string TourName { get; set; }
        public string TourIdString { get; set; }
        public int TourId { get; set; }
        public int NumberGITOfTour { get; set; }
        public int NumberCustomerOfTour { get; set; }
        public double Revenue { get; set; }
    }
}
