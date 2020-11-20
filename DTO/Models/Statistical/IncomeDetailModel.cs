using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Models.Statistical
{
    public class IncomeDetailModel
    {
        public string GITName { get; set; }
        public string GITIdString { get; set; }
        public double Revenue { get; set; }
        public double Expense { get; set; }
        public double Income { get; set; }
    }
}
