using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    public class WarehouseReceiptDetailViewModel
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaNhap { get; set; }

        [Required(ErrorMessage = "Nhập số lô")]
        public string SoLo { get; set; }

        [Required(ErrorMessage = "Nhập hạn dùng")]
        public DateTime HanSD { get; set; }
    }
}