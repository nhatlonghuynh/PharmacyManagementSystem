using Microsoft.AspNet.Identity;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Tokenizer.Symbols;
using System.Data.Entity;

namespace QuanLyNhaThuoc.Areas.Seller_Staff.Controllers
{
    [Authorize(Roles = "Seller_Staff")]
    public class HomeController : Controller
    {
        // GET: Seller/Home
        private AppDbContext db = new AppDbContext();
        public ActionResult Index()
        {
            var userId = User.Identity.GetUserId();
            var today = DateTime.Now.Date;
            var tomorrow = today.AddDays(1);

            var model = new SellerDashboardViewModel();

            // --- 1. SỐ LIỆU CÁ NHÂN (REAL-TIME) ---
            // Lấy các đơn hàng do CHÍNH user này tạo trong HÔM NAY
            var myOrders = db.HoaDon
                .Where(o => o.Employee.Account.Id == userId && o.NgayDuyet >= today && o.NgayDuyet < tomorrow)
                .ToList();

            model.SoDonDaBan = myOrders.Count();
            model.DoanhSoCaNhan = myOrders.Sum(o => o.TongTien);

            // --- 2. GỢI Ý BÁN HÀNG (REAL DATA) ---
            // Logic: Lấy 5 lô thuốc còn hạn dưới 90 ngày nhưng vẫn còn tồn kho
            // Mục đích: Nhắc nhân viên "Khách hỏi thuốc này thì nhớ lấy lô này bán trước"
            var warningDate = today.AddDays(90);

            var rawData = db.TonKho
    .Where(b => b.HanSD <= warningDate && b.HanSD > today && b.SoLuongTon > 0)
    .Include(b => b.SanPham)
    .OrderBy(b => b.HanSD)
    .Take(5)
    .Select(b => new
    {
        // Chỉ lấy những trường cần thiết
        TenSP = b.SanPham != null ? b.SanPham.tenSP : "Lỗi tên thuốc",
        SoLo = b.SoLo,
        TonKho = b.SoLuongTon,
        HanSD = b.HanSD
    })
    .ToList(); // <--- QUAN TRỌNG: Lệnh này ngắt kết nối với SQL, đưa dữ liệu về RAM

            // BƯỚC 2: Tính toán số ngày còn lại bằng C# (Ở RAM thì trừ ngày thoải mái)
            var rawData2 = db.TonKho
    .Where(b => b.HanSD <= warningDate && b.HanSD > today && b.SoLuongTon > 0)
    .Include(b => b.SanPham)
    .OrderBy(b => b.HanSD)
    .Take(5)
    .Select(b => new
    {
        // Lấy các trường cần thiết ra một biến tạm (Anonymous Type)
        TenSP = b.SanPham != null ? b.SanPham.tenSP : "Lỗi tên thuốc",
        SoLo = b.SoLo,
        TonKho = b.SoLuongTon,
        HanSD = b.HanSD // Giả sử HanSD trong DB là kiểu DateTime hoặc DateTime?
    })
    .ToList();

            // --- BƯỚC 2: Xử lý tính toán ngày tháng trên RAM (C# thuần túy) ---
            // Kiểm tra rawData có null không cho chắc chắn
            if (rawData != null)
            {
                model.ThuocCanUuTien = rawData.Select(item => new PriorityProductViewModel
                {
                    TenThuoc = item.TenSP,
                    SoLo = item.SoLo,
                    TonKho = item.TonKho,

                    // Code an toàn: Kiểm tra nếu HanSD có giá trị thì mới trừ, nếu null thì trả về 0
                    // (item.HanSD - today).Days
                    SoNgayConLai = item.HanSD != null
                                   ? (item.HanSD - today).Days
                                   : 0
                }).ToList();
            }
            else
            {
                // Nếu không lấy được dữ liệu thì khởi tạo list rỗng để không lỗi View
                model.ThuocCanUuTien = new List<PriorityProductViewModel>();
            }

            // --- 3. LỊCH SỬ GIAO DỊCH ---
            model.LichSuBanHang = myOrders
                .OrderByDescending(o => o.NgayDuyet)
                .Take(5)
                .Select(o => new RecentOrderViewModel
                {
                    MaDon = "#" + o.MaHD,
                    GioBan = o.NgayDuyet.Value.ToString("HH:mm"),
                    // Kiểm tra null an toàn cho Khách hàng
                    TenNhanVien = (o.Customer != null) ? o.Customer.HoTen : "Khách vãng lai",
                    TongTien = o.TongTien,
                    TrangThai = "Hoàn tất"
                }).ToList();

            return View(model);
        }
    }
}