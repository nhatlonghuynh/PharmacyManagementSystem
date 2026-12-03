using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("ChucVu")]
    public class Position
    {
        [Key]
        public int MaChucVu { get; set; }

        [Required]
        [StringLength(50)]
        public string TenChucVu { get; set; } 

        public string MoTa { get; set; }

        public virtual ICollection<Employee> NhanViens { get; set; }
    }
}