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

        public int? MaKH { get; set; } // Nullable vì có thể khách vãng lai không cần lưu hồ sơ
        [ForeignKey("MaKH")]
        public virtual Customer Customer { get; set; }

        // THÊM: Trỏ về bảng Employee (int) - Ai là người bán đơn này?
        public int? MaNV { get; set; }
        [ForeignKey("MaNV")]
        public virtual Employee Employee { get; set; }

        [Required]
        public DateTime NgayDat { get; set; } = DateTime.Now;

        [StringLength(255)]
        public string DiaChiNhanHang { get; set; }

        [Required]
        public decimal TongTien { get; set; }
        public string PayOSOrderCode { get; set; }
        public string HinhThucNhanHang { get; set; }

        [StringLength(255)]
        public string TrangThai { get; set; } = "Chờ xử lý";
        public string GhiChu { get; set; }
        public string AnhChuyenKhoang { get; set; }
        public int? DiemDaDung { get; set; }
        public string TrangThaiThanhToan { get; set; } = "Chưa thanh toán";
        public DateTime? NgayDuyet { get; set; } = null;
        public DateTime? NgayNhanHang { get; set; } = null;
        public string NguoiDuyet { get; set; } = null;
        // 🔹 Quan hệ 1 - n với OrderDetail
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

    }
}