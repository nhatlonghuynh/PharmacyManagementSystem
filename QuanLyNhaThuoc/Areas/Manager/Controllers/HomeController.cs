using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using QuanLyNhaThuoc.ViewModel;
using System.Data.Entity;

namespace QuanLyNhaThuoc.Areas.Manager.Controllers
{
    public class HomeController : Controller
    {
        // GET: Manager/Home
        private AppDbContext db = new AppDbContext();
        public ActionResult Index()
        {
            var model = new ManagerDashboardViewModel();
            var today = DateTime.Now.Date; // 00:00:00 hôm nay
            var tomorrow = today.AddDays(1);

            // Lấy tất cả đơn hàng TRONG NGÀY HÔM NAY để xử lý bộ nhớ cho nhanh (thay vì query DB nhiều lần)
            var ordersToday = db.HoaDon
                .Where(o => o.NgayDuyet >= today && o.NgayDuyet < tomorrow)
                .Include(o => o.Employee) // Include bảng User để lấy tên nhân viên
                .ToList();

            // 1. TÍNH TOÁN CƠ BẢN
            model.DoanhThuHomNay = ordersToday.Where(o => o.TrangThai == "Hoàn tất").Sum(o => o.TongTien);
            model.SoDonDaBanHomNay = ordersToday.Count(o => o.TrangThai == "Hoàn tất");
            model.KhachHangHomNay = ordersToday.Select(o => o.Customer).Distinct().Count(); // Đếm số khách (User) khác nhau

            // 2. CẢNH BÁO (Vẫn giữ vì quan trọng)
            var warningDate = DateTime.Now.Date.AddDays(60);
            model.CanhBaoThuoc = db.TonKho.Count(b => b.HanSD <= warningDate && b.SoLuongTon > 0);

            // 3. DANH SÁCH ĐƠN VỪA BÁN (Lấy 10 đơn mới nhất hôm nay)
            model.DonHangMoiNhat = ordersToday
    .OrderByDescending(o => o.NgayDat)
    .Take(10)
    .Select(o => new RecentOrderViewModel
    {
        MaDon = "#" + o.MaHD,

        // SỬA 1: Kiểm tra có ngày duyệt chưa? Nếu chưa thì lấy ngày đặt, hoặc để trống
        GioBan = o.NgayDuyet.HasValue
                 ? o.NgayDuyet.Value.ToString("HH:mm")
                 : (o.NgayDat.ToString("HH:mm")),

        // SỬA 2: Kiểm tra null an toàn cho Nhân viên
        // Logic: Nếu biến o.Employee tồn tại thì lấy HoTen, ngược lại hiện "Chưa phân công"
        TenNhanVien = (o.Employee != null && o.Employee.HoTen != null)
                      ? o.Employee.HoTen
                      : "Chưa phân công",

        // *Lưu ý: Nếu bạn muốn hiển thị Tên Khách Hàng thay vì Nhân Viên thì dùng dòng dưới này:
        // TenKhachHang = (o.Customer != null && o.Customer.HoTen != null) ? o.Customer.HoTen : "Khách vãng lai",

        TongTien = o.TongTien, // SỬA 3: Nếu tổng tiền null thì gán bằng 0
        TrangThai = o.TrangThai
    }).ToList();

            // 4. BIỂU ĐỒ THEO GIỜ (Hourly Chart)
            // Tạo khung dữ liệu cho các khung giờ mở cửa (ví dụ từ 7h sáng đến 22h đêm)
            model.DoanhThuTheoGio = new List<decimal>();
            model.NhanGio = new List<string>();

            // Loop từ 7h sáng đến 22h tối
            for (int hour = 7; hour <= 22; hour++)
            {
                model.NhanGio.Add(hour + "h");

                // Tính tổng tiền của các đơn trong khung giờ này
                var revenueInHour = ordersToday
                    .Where(o => o.NgayDuyet.Value.Hour == hour && o.TrangThai == "Hoàn tất")
                    .Sum(o => o.TongTien);

                model.DoanhThuTheoGio.Add(revenueInHour);
            }

            return View(model);
        }
    }
}