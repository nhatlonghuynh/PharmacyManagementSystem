using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    public class WarehouseReceiptViewModel
    {
        public int MaPhieuNhap { get; set; }

        [Required(ErrorMessage = "Ngày nhập hàng là bắt buộc")]
        [DataType(DataType.Date)]
        public DateTime NgayNhapHang { get; set; } = DateTime.Now;

        public string GhiChu { get; set; }

        // Danh sách chi tiết (Detail)
        public List<WarehouseReceiptDetailViewModel> ChiTiet { get; set; } = new List<WarehouseReceiptDetailViewModel>();
    }
}