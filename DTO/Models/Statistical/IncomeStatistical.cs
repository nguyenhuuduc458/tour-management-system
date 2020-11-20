using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Models.Statistical
{
    public class IncomeStatistical
    {
        public string TourName { get; set; }
        public int TourId { get; set; }
        public string TourIdString { get; set; }
        public double Revenue { get; set; }
        public double Expense { get; set; }
        public double Income { get; set; }
    }
}
