using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Models
{
    public class TourDetailModel {
        public string LocationName { get; set; }
        public int Id { get; set; }
        public string TourId { get; set; }
        public string LocationId { get; set; }
        public byte OrderNumber { get; set; }
    }
}
