using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    public class Categories
    {
        [Key]
        public int maLoai {  get; set; }
        public string tenLoai {  get; set; }
    }
}