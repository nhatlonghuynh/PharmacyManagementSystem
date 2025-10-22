using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    public class Promotion
    {
        [Key]
        public int MaKM { get; set; }

        public string TenKM { get; set; }

        public string MoTa { get; set; }
        public string hinhAnh { get; set; }
        public decimal GiaTri { get; set; }   

        public decimal DieuKien { get; set; } 

        public DateTime NgayBatDau { get; set; }

        public DateTime NgayKetThuc { get; set; }

        public bool TrangThai { get; set; } 

        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}