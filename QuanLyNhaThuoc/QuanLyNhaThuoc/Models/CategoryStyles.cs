using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace QuanLyNhaThuoc.Models
{
    [Table("LoaiDanhMuc")]
    public class CategoryStyles
    {
        [Key]
        public int MaLoaiDanhMuc { get; set; }
        public String TenLoaiDanhMuc { get; set; }
    }
}