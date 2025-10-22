using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace QuanLyNhaThuoc.Models
{
    public class Products
    {
        [Key]
        public int maSP { get; set; }
        public string tenSP { get; set; }
        public string anh {  get; set; }
        public string CachSD { get; set; }
        public string donVi {  get; set; }
        public decimal donGia {  get; set; }
        public DateTime? hanSD { get; set; }
        public string congDung { get; set; }
        public string thanhPhan { get; set; }
        public int maLoai { get; set; }
        public int maNCC { get; set; }
        public virtual Categories Category { get; set; }
        public virtual Brands Brand { get; set; }
    }
}