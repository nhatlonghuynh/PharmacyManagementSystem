using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.ViewModel
{
    public class UpdatePriceVM
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string Anh { get; set; }
        public string DonVi { get; set; }

        // Giá hiện tại (để hiển thị tham khảo)
        public decimal GiaHienTai { get; set; }

        // Giá mới muốn cập nhật (Input)
        [Required(ErrorMessage = "Vui lòng nhập giá bán mới")]
        [Range(1000, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn 1.000đ")]
        public decimal GiaMoi { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn ngày áp dụng")]
        public DateTime NgayApDung { get; set; }

        // Danh sách lịch sử giá để hiển thị bảng chọn
        public List<Price> LichSuGia { get; set; }
    }
}