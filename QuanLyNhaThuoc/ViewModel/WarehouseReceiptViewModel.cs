using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    public class WarehouseReceiptViewModel
    {
        public List<int> SelectedRequestIds { get; set; }

        public int MaNCC { get; set; } // Để lưu NCC
        public DateTime NgayNhapHang { get; set; }
        public string GhiChu { get; set; }
        public List<WarehouseReceiptDetailViewModel> ChiTiet { get; set; }
    }
}