using QuanLyNhaThuoc.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("NhanVien")]
    public class Employee
    {
        [Key]
        public int MaNV { get; set; }

        [Required]
        public string HoTen { get; set; }

        public DateTime NgaySinh { get; set; }
        public string DiaChi { get; set; }
        public string SDT { get; set; }
        public string CCCD { get; set; }

        // Liên kết Chức vụ
        public int MaChucVu { get; set; }
        [ForeignKey("MaChucVu")]
        public virtual Position ChucVu { get; set; }

        // Liên kết Tài khoản đăng nhập (Có thể null nếu nhân viên chưa được cấp nick)
        public string AccountId { get; set; }
        [ForeignKey("AccountId")]
        public virtual AppUser Account { get; set; }

        // Nhân viên có thể lập nhiều phiếu nhập, hóa đơn
        public virtual ICollection<WarehouseReceipt> PhieuNhaps { get; set; }
        public virtual ICollection<Order> HoaDons { get; set; }
    }
}