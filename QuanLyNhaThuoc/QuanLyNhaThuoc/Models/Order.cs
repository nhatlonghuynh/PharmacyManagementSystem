using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;

namespace QuanLyNhaThuoc.Models
{
    [Table("HoaDon")]
    public class Order
    {
        [Key]
        public int MaHD { get; set; }

        [Required]
        [ForeignKey("Customer")]
        public string MaKH { get; set; }

        [Required]
        public DateTime NgayDat { get; set; } = DateTime.Now;

        [Required]
        public decimal TongTien { get; set; }


        [StringLength(255)]
        public string TrangThai { get; set; } = "Chờ xử lý";
        public string GhiChu { get; set; }
        public string AnhChuyenKhoang { get; set; }
        public string TrangThaiThanhToan { get; set; } = "Chưa thanh toán";
        public DateTime? NgayDuyet { get; set; } = null;
        public DateTime? NgayNhanHang { get; set; } = null;

        // 🔹 Quan hệ 1 - n với OrderDetail
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

        // 🔹 Quan hệ n - 1 với Customer
        public virtual AppUser Customer { get; set; }
    }
}