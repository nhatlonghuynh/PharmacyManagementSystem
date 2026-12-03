using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.ViewModel
{
    public class ProductSelectionViewModel
    {
        public int maSP { get; set; }
        public string tenSP { get; set; }
        public decimal GiaNhap { get; set; }
        public int MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string TrangThai {  get; set; }
    }
}