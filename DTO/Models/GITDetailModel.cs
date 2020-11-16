using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Models
{
    public class GITDetailModel 
    {
        public int Id { get; set; }
        public int GITId { get; set; }
        public string CustomerId { get; set; }
        public string Note { get; set; }
    }
}
