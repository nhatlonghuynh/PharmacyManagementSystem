using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using QuanLyNhaThuoc.Identity;

namespace QuanLyNhaThuoc.Models
{
    [Table("QuanLyPhieuGiamGia")]
    public class CouponManager
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Coupon")]
        public int MaPhieuGiamGia { get; set; }
        public int MaKhachHang { get; set; }
        [ForeignKey("MaKhachHang")]
        public virtual Customer Customer { get; set; }
        [ForeignKey("Order")]
        public int MaHD { get; set; }
        public DateTime NgayNhan { get; set; }
        public DateTime NgayHetHan { get; set; }
        public string TrangThai { get; set; }
        public virtual Coupon Coupon { get; set; }
        public virtual Order Order { get; set; }
    }
}