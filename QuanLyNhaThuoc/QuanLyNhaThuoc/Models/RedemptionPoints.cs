using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using QuanLyNhaThuoc.Identity;

namespace QuanLyNhaThuoc.Models
{
    [Table("DiemThuong")]
    public class RedemptionPoints
    {
        [Key]
        public string MaKH { get; set; }

        public int Diem { get; set; }
        public int TongDiemTichLuy { get; set; }
        public string CapDoKhachHang { get; set; }

        // Chỉ giữ thuộc tính điều hướng, KHÔNG thêm [ForeignKey] ở đây
        public virtual AppUser User { get; set; }
    }
}