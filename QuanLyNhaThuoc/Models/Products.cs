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
        [Required(ErrorMessage = "Vui lòng cung cấp tên sản phẩm")]
        public string tenSP { get; set; }
        public string anh {  get; set; }
        [Required(ErrorMessage = "Vui lòng điền vào cách sử dụng sản phẩm")]
        public string CachSD { get; set; }
        [Required(ErrorMessage = "Vui lòng điền vào đơn vị")]
        public string donVi {  get; set; }
        [Required(ErrorMessage = "Vui lòng điền vào giá sản phẩm")]
        public decimal donGia {  get; set; }
        [Required(ErrorMessage = "Vui lòng cung cấp hạn sử dụng sản phẩm")]
        public DateTime? hanSD { get; set; }
        [Required(ErrorMessage = "Vui lòng điền vào công dụng sản phẩm")]
        public string congDung { get; set; }
        [Required(ErrorMessage = "Vui lòng cho biết thành phần")]
        public string thanhPhan { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn loại sản phẩm")]
        public int maLoai { get; set; }
        [Required(ErrorMessage = "Vui lòng cho biết nhà cung cấp")]
        public int maNCC { get; set; }
        public virtual Categories Category { get; set; }
        public virtual Brands Brand { get; set; }
    }
}