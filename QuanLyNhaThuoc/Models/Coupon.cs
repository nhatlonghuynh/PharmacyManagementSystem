using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("PhieuGiamGia")]
    public class Coupon
    {
        [Key]
        public int Id { get; set; }
        public string TenPhieu  { get; set; }
        public decimal GiaTriGiam { get; set; }
        public string MoTa  { get; set; }
    }
}