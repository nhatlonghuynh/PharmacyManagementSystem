using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("PhieuDeXuat")]
    public class PurchaseRequest
    {
        [Key]
        public int MaPhieuDeXuat { get; set; }

        [Display(Name = "Ngày lập")]
        public DateTime NgayLap { get; set; } = DateTime.Now;

        [Display(Name = "Người lập")]
        public string NguoiLap { get; set; } // Lưu Username người tạo

        [Display(Name = "Nhà cung cấp")]
        public int maNCC { get; set; } // Đề xuất thường gom theo NCC để tiện đặt hàng

        [Display(Name = "Ghi chú")]
        public string GhiChu { get; set; } // Lý do nhập: "Hết hàng", "Mùa dịch", v.v.

        // --- Thông tin Duyệt (Chỉ Quản lý được sửa) ---
        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = "Chờ duyệt"; // Các trạng thái: "Chờ duyệt", "Đã duyệt", "Từ chối", "Đã nhập kho"

        [Display(Name = "Ngày duyệt")]
        public DateTime? NgayDuyet { get; set; }

        [Display(Name = "Người duyệt")]
        public string NguoiDuyet { get; set; }

        [Display(Name = "Tổng tiền dự kiến")]
        public decimal TongTienDuKien { get; set; } // Tổng tiền ước tính để Quản lý cân đối ngân sách

        // Relationship
        [ForeignKey("maNCC")]
        public virtual Brands NhaCungCap { get; set; }

        public virtual ICollection<PurchaseRequestDetail> ChiTietDeXuats { get; set; }
    }
}
