using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhaThuoc.Models
{
    [Table("ChiTietToaThuoc")]
    public class PrescriptionDetails
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Prescription")]
        public int MaToa { get; set; }
        public int MaSP { get; set; }
        public virtual Prescription Prescription { get; set; }
        public virtual Products Product { get; set; }
    }
}