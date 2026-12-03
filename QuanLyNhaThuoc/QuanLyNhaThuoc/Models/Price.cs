using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("GiaBan")]
    public class Price
    {
        [Key]
        public int Id { get; set; }
        public int MaThuoc { get; set; }
        public decimal GiaBan { get; set; }
        public DateTime NgayApDung { get; set; }
        [ForeignKey("MaThuoc")]
        public virtual Products SanPham { get; set; }
    }
}