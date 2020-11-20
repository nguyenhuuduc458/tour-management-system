using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Models.Statistical
{
    public class ExpenseStatisticalModel
    {
        public string GITName { get; set; }
        public string GITIdString { get; set; }
        public int GITId { get; set; }
        public double ExpenseValue { get; set; }
        public void toString()
        {
            Console.WriteLine("ExpenseStatisticalModel :" + GITName + "," + ExpenseValue + ",");
        }
    }
}
