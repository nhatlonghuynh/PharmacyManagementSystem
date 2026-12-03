using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.ViewModel
{
    public class ManagerDashboardViewModel
    {
        // 1. Kết quả kinh doanh HÔM NAY
        public decimal DoanhThuHomNay { get; set; }
        public int SoDonDaBanHomNay { get; set; }
        public int KhachHangHomNay { get; set; } // Số khách ghé mua

        // 2. Cảnh báo (Luôn cần thiết)
        public int CanhBaoThuoc { get; set; } // Tổng hợp (Hết hạn + Hết hàng)

        // 3. Biểu đồ diễn biến doanh thu TRONG NGÀY (Theo giờ: 8h, 9h, 10h...)
        public List<decimal> DoanhThuTheoGio { get; set; } // Mảng 24 số cho 24 giờ
        public List<string> NhanGio { get; set; } // Label giờ

        // 4. Danh sách các đơn vừa bán xong (Real-time feed)
        public List<RecentOrderViewModel> DonHangMoiNhat { get; set; }
    }

    public class RecentOrderViewModel
    {
        public string MaDon { get; set; }
        public string GioBan { get; set; } // VD: 10:30
        public string TenNhanVien { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; }
    }
}