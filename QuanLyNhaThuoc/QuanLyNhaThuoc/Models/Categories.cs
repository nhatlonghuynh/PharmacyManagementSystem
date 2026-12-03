using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("DanhMuc")]
    public class Categories
    {
        [Key]
        public int maLoai {  get; set; }
        [Required(ErrorMessage = "Vui lòng điền vào tên loại sản phẩm")]
        public string tenLoai {  get; set; }
        public int MaLoaiDanhMuc { get; set; }
        public virtual CategoryStyles Styles { get; set; }
    }
}