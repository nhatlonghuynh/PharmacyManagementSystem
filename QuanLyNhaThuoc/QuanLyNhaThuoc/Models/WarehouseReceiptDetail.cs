using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("ChiTietPhieuNhap")]
    public class WarehouseReceiptDetail
    {
        [Key]
        public int Id { get; set; }
        public int MaPhieuNhap { get; set; }
        public int maSP { get; set; }
        public string SoLo  { get; set; }
        public DateTime HanSD { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal ThanhTien { get; set; }
        public virtual WarehouseReceipt PhieuNhap { get; set; }
        public virtual Products SanPham { get; set; }
    }
}