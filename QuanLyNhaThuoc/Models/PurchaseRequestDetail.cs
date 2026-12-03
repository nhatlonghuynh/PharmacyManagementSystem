using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("ChiTietPhieuDeXuat")]
    public class PurchaseRequestDetail
    {
        [Key]
        public int Id { get; set; }

        public int MaPhieuDeXuat { get; set; }

        public int MaSP { get; set; }

        // --- Số lượng ---
        [Required]
        [Display(Name = "Số lượng đề xuất")]
        public int SoLuongDeXuat { get; set; } // Số lượng nhân viên muốn nhập

        [Display(Name = "Số lượng được duyệt")]
        public int SoLuongDuyet { get; set; } = 0; // Số lượng Quản lý chốt (Có thể = hoặc < SL Đề xuất)

        // --- Giá cả ---
        [Display(Name = "Giá nhập dự kiến")]
        public decimal GiaDuKien { get; set; } // Lấy giá nhập gần nhất hoặc giá niêm yết của NCC

        [Display(Name = "Thành tiền dự kiến")]
        public decimal ThanhTienDuKien { get; set; } // = SoLuongDuyet * GiaDuKien

        // Relationship
        [ForeignKey("MaPhieuDeXuat")]
        public virtual PurchaseRequest PhieuDeXuat { get; set; }

        [ForeignKey("MaSP")]
        public virtual Products SanPham { get; set; }
    }
}