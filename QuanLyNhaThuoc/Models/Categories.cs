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
        [Required(ErrorMessage = "Vui lòng điền vào tên loại sản phẩm")]
        public string tenLoai {  get; set; }
    }
}