using QuanLyNhaThuoc.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("KhachHang")]
    public class Customer
    {
        [Key]
        public int MaKH { get; set; } // Dùng INT thay vì String UUID

        [Required]
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; } // Dùng để tra cứu nhanh
        public string DiaChi { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string GioiTinh { get; set; }

        // Tích hợp điểm thưởng vào bảng Khách Hàng luôn (Bỏ bảng DiemThuong riêng lẻ nếu quan hệ 1-1)
        public int DiemTichLuy { get; set; } = 0;
        public string CapDothanhVien { get; set; } = "Mới"; // Đồng, Bạc, Vàng...

        // Liên kết Tài khoản (Khách vãng lai mua tại quầy thì Null, khách Online thì có ID)
        public string AccountId { get; set; }
        [ForeignKey("AccountId")]
        public virtual AppUser Account { get; set; }

        // Các quan hệ
        public virtual ICollection<Order> HoaDons { get; set; }
        public virtual ICollection<Prescription> ToaThuocs { get; set; }
        public virtual ICollection<CouponManager> PhieuGiamGias { get; set; }
    }
}