using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Models
{
    public class TourModel
    {
        [Display(Name ="Số thứ tự")]
        public int Id { get; set; }

        [Display(Name ="Mã tour")]
        public string TourId { get; set; }

        [Display(Name = "Mã loại tour int")]
        public int TourTypeIdInt { get; set; }
        [Display(Name = "Mã giá tour")]
        public string TourTypeId { get; set; }

        [Display(Name = "Tên loại tour")]
        public string TourTypeName { get; set; }


        [Display(Name = "Mã giá tour")]
        public int? TourPriceId { get; set; }


        [Display(Name = "Tên tour")]
        public string TourName { get; set; }

        [Display(Name ="Đặc điểm")]
        public string TourFeature { get; set; }

        [Display(Name ="Khởi hành")]
        public string TourDep { get; set; }

        [Display(Name ="Điểm đến")]
        public string TourDes { get; set; }

        [Display(Name = "Giá tour") ]
        public double TourPrice { get; set; }

        [Display(Name = "Giá tour")]
        public string TourPriceString { get; set; }

    }
}
