using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.ViewModel
{
    public class InventoryDashboardViewModel
    {
        // Thống kê tổng quan
        public int TongSanPham { get; set; }
        public decimal TongGiaTriKho { get; set; }
        public int SoLoSapHetHan { get; set; }
        public int SoSanPhamCanNhap { get; set; }

        // Danh sách chi tiết
        public List<InventoryItemViewModel> ListSapHetHan { get; set; } // Lô sắp hết hạn
        public List<InventoryItemViewModel> ListTonKhoThap { get; set; } // Sản phẩm sắp hết
    }
}