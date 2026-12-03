using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuanLyNhaThuoc.Identity;

namespace QuanLyNhaThuoc.Models
{
    [Table("ToaThuoc")]
    public class Prescription
    {
        [Key]
        public int id { get; set; }
        public int MaKH { get; set; }
        [ForeignKey("MaKH")]
        public virtual Customer Customer { get; set; }
        public int MaHD { get; set; }
        public string Path { get; set; }
        public string PathStyle { get; set; }
        public string DoctorName { get; set; }
        public string diagnosis { get; set; }
        public virtual Order Order { get; set; }
    }
}