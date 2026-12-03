using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("ChiTietHoaDon")]
    public class OrderDetail
    {
        [Key, Column(Order = 0)]
        [ForeignKey("Order")]
        public int MaHD { get; set; }

        [Key, Column(Order = 1)]
        [ForeignKey("Product")]
        public int MaSP { get; set; }

        [Required]
        public int SoLuong { get; set; }

        [Required]
        public decimal DonGia { get; set; }

        [NotMapped]
        public decimal ThanhTien { get; set; }

        // 🔹 Quan hệ n - 1
        public virtual Order Order { get; set; }
        public virtual Products Product { get; set; }
    }
}