using iTextSharp.text;
using iTextSharp.text.pdf;
using QuanLyNhaThuoc.Identity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin, Manager")]
    public class ReportController : Controller
    {
        // GET: Admin/Report
        
        public ActionResult Index(DateTime? selectedDate, string selectedMonth)
        {
            using (var db = new AppDbContext())
            {
                // --- 1. Xử lý thời gian ---
                DateTime today = DateTime.Today;
                DateTime startDate = selectedDate ?? today;

                int month = !string.IsNullOrEmpty(selectedMonth) ? int.Parse(selectedMonth.Split('-')[1]) : DateTime.Now.Month;
                int year = !string.IsNullOrEmpty(selectedMonth) ? int.Parse(selectedMonth.Split('-')[0]) : DateTime.Now.Year;
                int currentYear = DateTime.Now.Year;

                // --- 2. Thống kê số liệu tổng quan ---
                var doanhThuHomNay = db.HoaDon
                    .Where(o => o.NgayNhanHang != null && DbFunctions.TruncateTime(o.NgayNhanHang) == startDate.Date && o.TrangThai == "Hoàn tất")
                    .Sum(o => (decimal?)o.TongTien) ?? 0;

                var doanhThuThang = db.HoaDon
                    .Where(o => o.NgayNhanHang != null && o.NgayNhanHang.Value.Month == month && o.NgayNhanHang.Value.Year == year && o.TrangThai == "Hoàn tất")
                    .Sum(o => (decimal?)o.TongTien) ?? 0;

                var donHangHomNay = db.HoaDon
                    .Count(o => DbFunctions.TruncateTime(o.NgayDat) == startDate.Date);

                var donHangThang = db.HoaDon
                    .Count(o => o.NgayDat.Month == month && o.NgayDat.Year == year);

                // --- 3. Dữ liệu biểu đồ (7 ngày qua) ---
                var sevenDaysAgo = today.AddDays(-6);
                var weeklyData = db.HoaDon
                    .Where(o => o.NgayNhanHang >= sevenDaysAgo && o.TrangThai == "Hoàn tất")
                    .GroupBy(o => DbFunctions.TruncateTime(o.NgayNhanHang))
                    .Select(g => new { Ngay = g.Key.Value, DoanhThu = g.Sum(x => (decimal?)x.TongTien) ?? 0, DonHang = g.Count() })
                    .ToList(); // Tải về RAM ngay

                var doanhThuTuan = new List<decimal>();
                var donHangTuan = new List<int>();
                var nhanNgay = new List<string>();

                for (int i = 6; i >= 0; i--)
                {
                    var d = today.AddDays(-i).Date;
                    var item = weeklyData.FirstOrDefault(x => x.Ngay == d);
                    nhanNgay.Add(d.ToString("dd/MM"));
                    doanhThuTuan.Add(item?.DoanhThu ?? 0);
                    donHangTuan.Add(item?.DonHang ?? 0);
                }

                // --- 4. Dữ liệu biểu đồ (12 tháng) ---
                var yearlyData = db.HoaDon
                    .Where(o => o.NgayNhanHang.Value.Year == currentYear && o.TrangThai == "Hoàn tất")
                    .GroupBy(o => o.NgayNhanHang.Value.Month)
                    .Select(g => new { Thang = g.Key, DoanhThu = g.Sum(x => (decimal?)x.TongTien) ?? 0, DonHang = g.Count() })
                    .ToList(); // Tải về RAM ngay

                var doanhThuNam = new List<decimal>();
                var donHangNam = new List<int>();
                var nhanThang = new List<string>();

                for (int m = 1; m <= 12; m++)
                {
                    var item = yearlyData.FirstOrDefault(x => x.Thang == m);
                    nhanThang.Add("Thg " + m);
                    doanhThuNam.Add(item?.DoanhThu ?? 0);
                    donHangNam.Add(item?.DonHang ?? 0);
                }

                // --- 5. Top 5 Sản phẩm bán chạy ---
                var topSanPham = db.ChiTietHoaDon
                    .GroupBy(d => d.MaSP)
                    .Select(g => new
                    {
                        MaSP = g.Key,
                        SoLuongBan = g.Sum(x => (int?)x.SoLuong) ?? 0
                    })
                    .OrderByDescending(x => x.SoLuongBan)
                    .Take(5)
                    .ToList() // Lấy ID và số lượng trước
                    .Join(db.SanPham,
                          t => t.MaSP,
                          p => p.maSP,
                          (t, p) => new { TenSP = p.tenSP, SoLuongBan = t.SoLuongBan })
                    .ToList();

                // --- 6. Thuốc sắp hết hàng (Tồn kho <= 10) ---
                var sapHetHang = db.TonKho
                    .GroupBy(t => t.MaThuoc)
                    .Select(g => new { MaSP = g.Key, TongTon = g.Sum(x => (int?)x.SoLuongTon) ?? 0 })
                    .Where(x => x.TongTon <= 10)
                    .OrderBy(x => x.TongTon)
                    .Take(10)
                    .ToList()
                    .Join(db.SanPham,
                          t => t.MaSP,
                          p => p.maSP,
                          (t, p) => new { TenSP = p.tenSP, TonKho = t.TongTon })
                    .ToList();

                // --- 7. Thuốc sắp hết hạn (Trong vòng 60 ngày) ---
                var limitDate = today.AddDays(60);
                var sapHetHan = db.TonKho
                    .Where(t => t.SoLuongTon > 0 && t.HanSD <= limitDate)
                    .OrderBy(t => t.HanSD)
                    .Take(10)
                    .Select(t => new { t.MaThuoc, t.HanSD })
                    .ToList()
                    .Join(db.SanPham,
                          t => t.MaThuoc,
                          p => p.maSP,
                          (t, p) => new { TenSP = p.tenSP, HanSD = t.HanSD })
                    .ToList();

                // --- TRUYỀN DỮ LIỆU SANG VIEW ---
                ViewBag.SelectedDate = selectedDate?.ToString("yyyy-MM-dd");
                ViewBag.SelectedMonth = selectedMonth;

                ViewBag.DoanhThuHomNay = doanhThuHomNay;
                ViewBag.DoanhThuThang = doanhThuThang;
                ViewBag.DonHangHomNay = donHangHomNay;
                ViewBag.DonHangThang = donHangThang;

                ViewBag.TuanLabels = nhanNgay;
                ViewBag.DoanhThuTuan = doanhThuTuan;
                ViewBag.DonHangTuan = donHangTuan;

                ViewBag.NamLabels = nhanThang;
                ViewBag.DoanhThuNam = doanhThuNam;
                ViewBag.DonHangNam = donHangNam;

                ViewBag.TopSanPham = topSanPham;
                ViewBag.SapHetHang = sapHetHang;
                ViewBag.SapHetHan = sapHetHan;

                return View();
            }
        }


        public ActionResult ExportToPdf()
        {
            AppDbContext db = new AppDbContext();

            var today = DateTime.Today;
            var month = DateTime.Now.Month;
            var year = DateTime.Now.Year;
            var tomorrow = today.AddDays(1);

            // --- Doanh thu hôm nay ---
            var doanhThuHomNay = db.HoaDon
                .Where(o => o.NgayNhanHang.HasValue &&
                            o.NgayNhanHang.Value >= today &&
                            o.NgayNhanHang.Value < tomorrow &&
                            o.TrangThai == "Hoàn tất")
                .Sum(o => (decimal?)o.TongTien) ?? 0;

            // --- Doanh thu tháng ---
            var doanhThuThang = db.HoaDon
                .Where(o => o.NgayNhanHang.HasValue &&
                            o.NgayNhanHang.Value.Month == month &&
                            o.NgayNhanHang.Value.Year == year &&
                            o.TrangThai == "Hoàn tất")
                .Sum(o => (decimal?)o.TongTien) ?? 0;

            // --- Top 5 sản phẩm bán chạy ---
            var topSanPham = db.ChiTietHoaDon
                .GroupBy(d => d.MaSP)
                .Select(g => new
                {
                    MaSP = g.Key,
                    TenSP = g.FirstOrDefault().Product.tenSP,
                    SoLuongBan = g.Sum(x => x.SoLuong)
                })
                .OrderByDescending(x => x.SoLuongBan)
                .Take(5)
                .ToList();

            // --- Thuốc sắp hết hàng ---
            var sapHetHang = db.TonKho
                .GroupBy(tk => tk.MaThuoc)
                .Select(g => new
                {
                    MaSP = g.Key,
                    TongTonKho = g.Sum(x => (int?)x.SoLuongTon) ?? 0
                })
                .Where(g => g.TongTonKho <= 10)
                .OrderBy(g => g.TongTonKho)
                .Take(10)
                .Join(db.SanPham,
                      tk => tk.MaSP,
                      sp => sp.maSP,
                      (tk, sp) => new { MaSP = sp.maSP, TenSP = sp.tenSP, TonKho = tk.TongTonKho })
                .ToList();

            // --- Thuốc sắp hết hạn hoặc đã hết hạn (Các lô còn tồn <= 60 ngày) ---
            var now = DateTime.Now;
            var limit = now.AddDays(60);

            // Lấy tất cả các lô còn tồn kho (SoLuongTon > 0) và HSD <= limit
            var sapHetHan = db.TonKho
                .Where(tk => tk.SoLuongTon > 0 && tk.HanSD <= limit)
                .OrderBy(tk => tk.HanSD)
                .Take(10)
                .Join(db.SanPham,
                      tk => tk.MaThuoc,
                      sp => sp.maSP,
                      (tk, sp) => new { MaSP = sp.maSP, TenSP = sp.tenSP, HanSD = tk.HanSD })
                .ToList();

            // --- Tạo file PDF ---
            using (MemoryStream ms = new MemoryStream())
            {
                // --- Font Unicode ---
                string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "times.ttf");
                BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

                Font fontTitle = new Font(bf, 18, Font.BOLD, BaseColor.BLUE);
                Font fontHeader = new Font(bf, 14, Font.BOLD);
                Font fontNormal = new Font(bf, 12, Font.NORMAL);

                Document doc = new Document(PageSize.A4, 36, 36, 36, 36);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                // --- Tiêu đề & Thông tin chung (Giữ nguyên) ---
                Paragraph title = new Paragraph("BÁO CÁO DOANH THU", fontTitle);
                title.Alignment = Element.ALIGN_CENTER;
                doc.Add(title);

                doc.Add(new Paragraph("Ngày tạo: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fontNormal));
                doc.Add(new Paragraph(" ", fontNormal));

                // --- Doanh thu (Giữ nguyên) ---
                doc.Add(new Paragraph($"Doanh thu hôm nay: {doanhThuHomNay:N0} đ", fontNormal));
                doc.Add(new Paragraph($"Doanh thu tháng {month}/{year}: {doanhThuThang:N0} đ", fontNormal));
                doc.Add(new Paragraph(" ", fontNormal));

                // --- Top sản phẩm ---
                doc.Add(new Paragraph("TOP 5 SẢN PHẨM BÁN CHẠY", fontHeader));
                doc.Add(new Paragraph(" "));

                PdfPTable tableTop = new PdfPTable(3);
                tableTop.WidthPercentage = 100;
                tableTop.SetWidths(new float[] { 20f, 60f, 20f });

                string[] headersTop = { "Mã SP", "Tên sản phẩm", "Số lượng bán" };
                foreach (var h in headersTop)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(h, fontHeader));
                    cell.BackgroundColor = new BaseColor(230, 230, 250);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    tableTop.AddCell(cell);
                }

                foreach (var sp in topSanPham)
                {
                    tableTop.AddCell(new Phrase(sp.MaSP.ToString(), fontNormal));
                    tableTop.AddCell(new Phrase(sp.TenSP, fontNormal));
                    tableTop.AddCell(new Phrase(sp.SoLuongBan.ToString(), fontNormal));
                }

                doc.Add(tableTop);
                doc.Add(new Paragraph(" ", fontNormal));

                // --- Thuốc sắp hết hàng (SỬ DỤNG CẤU TRÚC DỮ LIỆU MỚI) ---
                doc.Add(new Paragraph("THUỐC SẮP HẾT HÀNG", fontHeader));
                doc.Add(new Paragraph(" "));

                PdfPTable tableHetHang = new PdfPTable(3);
                tableHetHang.WidthPercentage = 100;
                tableHetHang.SetWidths(new float[] { 20f, 60f, 20f });

                string[] headersHetHang = { "Mã SP", "Tên sản phẩm", "Tổng Tồn kho" };
                foreach (var h in headersHetHang)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(h, fontHeader));
                    cell.BackgroundColor = new BaseColor(255, 240, 200);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    tableHetHang.AddCell(cell);
                }

                foreach (var sp in sapHetHang)
                {
                    tableHetHang.AddCell(new Phrase(sp.MaSP.ToString(), fontNormal));
                    tableHetHang.AddCell(new Phrase(sp.TenSP, fontNormal));
                    // Lấy từ trường TonKho đã được tính tổng
                    tableHetHang.AddCell(new Phrase(sp.TonKho.ToString(), fontNormal));
                }

                doc.Add(tableHetHang);
                doc.Add(new Paragraph(" ", fontNormal));

                // --- Thuốc sắp hết hạn / hết hạn (SỬ DỤNG CẤU TRÚC DỮ LIỆU MỚI) ---
                doc.Add(new Paragraph("THUỐC CÓ LÔ SẮP HẾT HẠN / HẾT HẠN", fontHeader));
                doc.Add(new Paragraph(" "));

                PdfPTable tableHetHan = new PdfPTable(3);
                tableHetHan.WidthPercentage = 100;
                tableHetHan.SetWidths(new float[] { 20f, 60f, 20f });

                string[] headersHetHan = { "Mã SP", "Tên sản phẩm", "Hạn sử dụng Lô Cận" };
                foreach (var h in headersHetHan)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(h, fontHeader));
                    cell.BackgroundColor = new BaseColor(255, 220, 220);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    tableHetHan.AddCell(cell);
                }

                foreach (var sp in sapHetHan)
                {
                    // Lấy từ trường HanSD của lô cận nhất
                    string hanSD = sp.HanSD.ToString("dd/MM/yyyy");
                    tableHetHan.AddCell(new Phrase(sp.MaSP.ToString(), fontNormal));
                    tableHetHan.AddCell(new Phrase(sp.TenSP, fontNormal));
                    tableHetHan.AddCell(new Phrase(hanSD, fontNormal));
                }

                doc.Add(tableHetHan);

                // --- Chân trang (Giữ nguyên) ---
                doc.Add(new Paragraph("\n\nNgười lập báo cáo: ......................................", fontNormal));
                doc.Add(new Paragraph("Ngày ký: " + DateTime.Now.ToString("dd/MM/yyyy"), fontNormal));

                doc.Close();

                byte[] bytes = ms.ToArray();
                return File(bytes, "application/pdf", "BaoCaoDoanhThu.pdf");
            }
        }
    }
}