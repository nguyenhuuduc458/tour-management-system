using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Models
{
    public class ExpenseStatisticalModel
    {
        public string GITName { get; set; }
        public string ExpenseValueString { get; set; }
        public double ExpenseValue { get; set; }
        public void toString()
        {
            Console.WriteLine("ExpenseStatisticalModel :" + GITName + "," + ExpenseValue + ",");
        }
    }
}
