using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    public class ProductViewModel
    {
        public int MaSP { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [Display(Name = "Tên sản phẩm")]
        public string TenSP { get; set; }

        [Display(Name = "Ảnh sản phẩm")]
        public string Anh { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập cách sử dụng")]
        [Display(Name = "Cách sử dụng")]
        public string CachSD { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn đơn vị tính")]
        [Display(Name = "Đơn vị tính")]
        public string DonVi { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập công dụng")]
        [Display(Name = "Công dụng")]
        public string CongDung { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập thành phần")]
        [Display(Name = "Thành phần")]
        public string ThanhPhan { get; set; }

        // --- Các trường dành cho việc CHỌN (Dropdown) và LƯU ---
        [Required(ErrorMessage = "Vui lòng chọn loại sản phẩm")]
        [Display(Name = "Loại sản phẩm")]
        public int MaLoai { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn nhà cung cấp")]
        [Display(Name = "Nhà cung cấp")]
        public int MaNCC { get; set; }

        // --- Các trường dành cho việc HIỂN THỊ (Index) ---
        public string TenLoai { get; set; }
        public string TenNCC { get; set; }

        // --- Xử lý GIÁ BÁN và KHO ---
        // REMOVE [Required] here because price is set later
        [Display(Name = "Giá bán")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn 0")]
        [DisplayFormat(DataFormatString = "{0:0,0}")]
        public decimal? GiaBan { get; set; } 

        public decimal? GiaNhap { get; set; }
        public DateTime? HanSD { get; set; }
        public int SoLuongTon { get; set; }
        public string TrangThai { get; set; }
    }
}