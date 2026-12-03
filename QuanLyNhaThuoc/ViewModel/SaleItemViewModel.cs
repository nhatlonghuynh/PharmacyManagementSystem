using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    public class SaleItemViewModel
    {
        [Required]
        public int MaSP { get; set; }
        [Required]
        [Range(1, 10000, ErrorMessage = "Số lượng không hợp lệ.")]
        public int SoLuong { get; set; }
        // Các trường này chỉ dùng để hiển thị/gợi ý trong View, Controller phải tự tính toán lại
        public decimal DonGiaHienThi { get; set; }
    }
}