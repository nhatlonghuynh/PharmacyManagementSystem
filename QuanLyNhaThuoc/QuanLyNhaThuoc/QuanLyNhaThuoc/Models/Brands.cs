using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace QuanLyNhaThuoc.Models
{
    public class Brands
    {
        [Key]
        public int maNCC { get; set; }
        public string tenNCC {  get; set; }
        public string diaChi { get; set; }
        public string SDT {  get; set; }
    }
}