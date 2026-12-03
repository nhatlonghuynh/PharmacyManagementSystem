using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("SanPham")]
    public class Products
    {
        [Key]
        public int maSP { get; set; }
        [Required(ErrorMessage = "Vui lòng cung cấp tên sản phẩm")]
        public string tenSP { get; set; }
        public string anh {  get; set; }
        [Required(ErrorMessage = "Vui lòng điền vào cách sử dụng sản phẩm")]
        public string CachSD { get; set; }
        [Required(ErrorMessage = "Vui lòng điền vào đơn vị")]
        public string donVi {  get; set; }
        [Required(ErrorMessage = "Vui lòng điền vào công dụng sản phẩm")]
        public string congDung { get; set;}
        [Required(ErrorMessage = "Vui lòng cho biết thành phần")]
        public string thanhPhan { get; set;}
        [Required(ErrorMessage = "Vui lòng chọn loại sản phẩm")]
        public int maLoai { get; set;}
        [Required(ErrorMessage = "Vui lòng cho biết nhà cung cấp")]
        public int maNCC { get; set;}
        public string TrangThai { get; set; } = "Chưa bán";
        public virtual Categories Category { get; set; }
        public virtual Brands Brand { get; set; }
    }
}