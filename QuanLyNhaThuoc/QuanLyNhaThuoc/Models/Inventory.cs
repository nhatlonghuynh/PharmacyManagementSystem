using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("TonKho")]
    public class Inventory
    {
        [Key]
        public int Id { get; set; }
        public int MaThuoc { get; set; }
        public string SoLo { get; set; }
        public DateTime HanSD { get; set; }
        public int SoLuongTon { get; set; }
        public DateTime NgayNhap { get; set; }
        public decimal GiaNhap { get; set; }
        [ForeignKey("MaThuoc")]
        public virtual Products SanPham { get; set; }
    }
}