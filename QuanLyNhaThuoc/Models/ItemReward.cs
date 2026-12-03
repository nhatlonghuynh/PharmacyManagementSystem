using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("QuaThuong")]
    public class ItemReward
    {
        [Key]
        public int Id { get; set; }
        public string TenQua { get; set; }
        public int DiemYeuCau { get; set; }
        public string HinhAnh { get; set; }
        public int SoLuong { get; set; }
        public int? MaPhieuGiamGia { get; set; }
        public virtual Coupon Coupon { get; set; }
    }
}