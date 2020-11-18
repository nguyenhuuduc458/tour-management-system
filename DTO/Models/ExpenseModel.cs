using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Models
{
    public class ExpenseModel : Expense
    {
        public string ExpenseTypeName { get; set; }
        public string ValueString { get; set; }
        public string ExpenseTypeId_String { get; set; }
    }
}
