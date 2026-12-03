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
        public string TenSP { get; set; } // Để hiển thị lại nếu validate lỗi
        public string SoLo { get; set; }

        [DataType(DataType.Date)]
        public DateTime HanSD { get; set; }

        public int SoLuong { get; set; }
        public decimal GiaNhap { get; set; }
    }
}