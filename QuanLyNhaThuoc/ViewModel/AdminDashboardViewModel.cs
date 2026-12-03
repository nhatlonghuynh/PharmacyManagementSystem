using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.ViewModel
{
    public class AdminDashboardViewModel
    {
        // 1. Thống kê số lượng (Card trên cùng)
        public int TongTaiKhoan { get; set; }
        public int TongNhomQuyen { get; set; } // Roles
        public int TongSanPham { get; set; }    // Để biết quy mô data thuốc
        public int TongDonHang { get; set; }    // Để biết quy mô data giao dịch

        // 2. Danh sách tài khoản mới đăng ký (để Admin kiểm duyệt)
        public List<UserAccountViewModel> TaiKhoanMoi { get; set; }

        // 3. Thống kê phân bổ quyền (Để vẽ biểu đồ tròn: bao nhiêu khách, bao nhiêu nhân viên)
        public List<RoleStatistic> ThongKeQuyen { get; set; }
    }

    public class UserAccountViewModel
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; } // Quyền hiện tại
        public DateTime NgayTao { get; set; } // Nếu bảng User chưa có ngày tạo, có thể tạm bỏ qua hoặc thêm vào
    }

    public class RoleStatistic
    {
        public string TenQuyen { get; set; }
        public int SoLuongUser { get; set; }
    }
}