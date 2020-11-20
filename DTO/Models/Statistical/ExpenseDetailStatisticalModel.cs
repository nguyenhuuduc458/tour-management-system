using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Models.Statistical
{
    public class ExpenseDetailStatisticalModel
    {
        public string ExpenseTypeName {get;set;}
        public string ExpenseTypeId { get; set; }
        public double Value { get; set; }
        public string ValueString { get; set; }
    }
}
