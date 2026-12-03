using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("PhieuNhap")]
    public class WarehouseReceipt
    {
        [Key]
        public int MaPhieuNhap { get; set; }
        public DateTime NgayLap { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public DateTime NgayNhapHang { get; set; }
        public int MaNV_Lap { get; set; }
        [ForeignKey("MaNV_Lap")]
        public virtual Employee NhanVienLap { get; set; }
        public string NguoiLap { get; set; }
        public string NguoiDuyet { get; set; }
        public string TrangThai { get; set; }
        public string GhiChu { get; set; }
        public int? MaPhieuDeXuat { get; set; }

        [ForeignKey("MaPhieuDeXuat")]
        public virtual PurchaseRequest PhieuDeXuat { get; set; }
        public virtual ICollection<WarehouseReceiptDetail> ChiTietPhieuNhaps { get; set; }
    }
}