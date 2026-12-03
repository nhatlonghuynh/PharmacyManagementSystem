using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.ViewModel
{
    public class SellerDashboardViewModel
    {
        // 1. KPI Cá nhân (Tính từ bảng Orders)
        public decimal DoanhSoCaNhan { get; set; }
        public int SoDonDaBan { get; set; }

        // 2. Thay "Thông báo giả" bằng "Cảnh báo kho thật"
        // Danh sách thuốc sắp hết hạn trong kho để nhân viên ưu tiên tư vấn
        public List<PriorityProductViewModel> ThuocCanUuTien { get; set; }

        // 3. Lịch sử bán hàng (Tính từ bảng Orders)
        public List<RecentOrderViewModel> LichSuBanHang { get; set; }
    }

    public class PriorityProductViewModel
    {
        public string TenThuoc { get; set; }
        public string SoLo { get; set; }
        public int TonKho { get; set; }
        public int SoNgayConLai { get; set; } // Hạn dùng còn bao nhiêu ngày
    }
}