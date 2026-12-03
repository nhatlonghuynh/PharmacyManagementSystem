using QuanLyNhaThuoc.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{

    [Table("DiaChi")]
    public class UserAddress
    {
        [Key]
        public int MaDC { get; set; }
        [ForeignKey("Customer")]
        public int MaKH { get; set; }
        public string Tinh { get; set; }
        public string Huyen { get; set; }
        public string Xa { get; set; }
        public string Duong { get; set; }
        public bool MacDinh { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public virtual Customer Customer { get; set; }
    }


}