using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhaThuoc.Models
{
    [Table("ChiTietKhuyenMai")]
    public class PromotionDetails
    {
        [Key]
        public int MaChiTietKM { get; set; }
        public int MaKM { get; set; }
        public int maSP { get; set; }
        public virtual Promotion KhuyenMai { get; set; }
        public virtual Products SanPham { get; set; }
    }
}