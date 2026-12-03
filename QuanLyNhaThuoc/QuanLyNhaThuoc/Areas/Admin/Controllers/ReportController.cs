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
    [Authorize(Roles = "Admin")]
    public class ReportController : Controller
    {
        // GET: Admin/Report
        
        public ActionResult Index(DateTime? selectedDate, string selectedMonth)
        {
            AppDbContext db = new AppDbContext();
            // --- 1. Xử lý Ngày & Tháng ---
            DateTime today = DateTime.Today;
            DateTime startDate = selectedDate ?? today;

            int month = !string.IsNullOrEmpty(selectedMonth) ? int.Parse(selectedMonth.Split('-')[1]) : DateTime.Now.Month;
            int year = !string.IsNullOrEmpty(selectedMonth) ? int.Parse(selectedMonth.Split('-')[0]) : DateTime.Now.Year;
            int currentYear = DateTime.Now.Year;


            // =========================================================================
            // === 2. TÍNH TOÁN DỮ LIỆU TỔNG QUAN BAN ĐẦU (Giữ nguyên) ===
            // =========================================================================

            // Doanh thu hôm nay hoặc ngày được chọn
            var doanhThuHomNay = db.HoaDon
                .Where(o => o.NgayNhanHang != null &&
                            DbFunctions.TruncateTime(o.NgayNhanHang) == startDate.Date &&
                            o.TrangThai == "Hoàn tất")
                .Sum(o => (decimal?)o.TongTien) ?? 0;

            // Doanh thu tháng này hoặc tháng được chọn
            var doanhThuThang = db.HoaDon
                .Where(o => o.NgayNhanHang != null &&
                            o.NgayNhanHang.Value.Month == month &&
                            o.NgayNhanHang.Value.Year == year &&
                            o.TrangThai == "Hoàn tất")
                .Sum(o => (decimal?)o.TongTien) ?? 0;

            // Số đơn hàng trong ngày
            var donHangHomNay = db.HoaDon
                .Count(o => DbFunctions.TruncateTime(o.NgayDat) == startDate.Date &&
                            o.TrangThai == "Hoàn tất");

            // Số đơn hàng trong tháng
            var donHangThang = db.HoaDon
                .Count(o => o.NgayDat.Month == month &&
                            o.NgayDat.Year == year &&
                            o.TrangThai == "Hoàn tất");


            // =========================================================================
            // === 3. TÍNH TOÁN CHUỖI DỮ LIỆU CHO BIỂU ĐỒ (LINE CHART) ===
            // =========================================================================

            // A. DOANH THU & ĐƠN HÀNG THEO NGÀY TRONG TUẦN (7 ngày gần nhất)
            var sevenDaysAgo = today.AddDays(-6);
            var weeklyData = db.HoaDon
                .Where(o => o.NgayNhanHang != null &&
                            o.NgayNhanHang >= sevenDaysAgo && o.NgayNhanHang <= today &&
                            o.TrangThai == "Hoàn tất")
                .GroupBy(o => DbFunctions.TruncateTime(o.NgayNhanHang))
                .Select(g => new
                {
                    Ngay = g.Key.Value,
                    DoanhThu = g.Sum(o => (decimal?)o.TongTien) ?? 0,
                    DonHang = g.Count()
                })
                .ToList();

            var doanhThuTuan = new List<decimal>();
            var donHangTuan = new List<int>();
            var nhanNgay = new List<string>();

            for (int i = 6; i >= 0; i--)
            {
                var date = today.AddDays(-i).Date;
                var data = weeklyData.FirstOrDefault(x => x.Ngay == date);

                nhanNgay.Add(date.ToString("dd/MM"));
                doanhThuTuan.Add(data?.DoanhThu ?? 0);
                donHangTuan.Add(data?.DonHang ?? 0);
            }

            // B. DOANH THU & ĐƠN HÀNG THEO THÁNG TRONG NĂM
            var yearlyData = db.HoaDon
                .Where(o => o.NgayNhanHang != null &&
                            o.NgayNhanHang.Value.Year == currentYear &&
                            o.TrangThai == "Hoàn tất")
                .GroupBy(o => o.NgayNhanHang.Value.Month) // Group theo Tháng (1-12)
                .Select(g => new
                {
                    Thang = g.Key,
                    DoanhThu = g.Sum(o => (decimal?)o.TongTien) ?? 0,
                    DonHang = g.Count()
                })
                .ToList();

            var doanhThuNam = new List<decimal>();
            var donHangNam = new List<int>();
            var nhanThang = new List<string>();

            for (int m = 1; m <= 12; m++)
            {
                var data = yearlyData.FirstOrDefault(x => x.Thang == m);
                nhanThang.Add("Thg " + m);
                doanhThuNam.Add(data?.DoanhThu ?? 0);
                donHangNam.Add(data?.DonHang ?? 0);
            }


            // =========================================================================
            // === 4. TÍNH TOÁN DỮ LIỆU BẢNG (Giữ nguyên) ===
            // =========================================================================

            // Thuốc sắp hết hàng (Tồn kho <= 20)
            var sapHetHang = db.TonKho
                .GroupBy(tk => tk.MaThuoc)
                .Select(g => new { MaSP = g.Key, TongTonKho = g.Sum(x => (int?)x.SoLuongTon) ?? 0 })
                .Where(g => g.TongTonKho <= 20)
                .Join(db.SanPham, tk => tk.MaSP, sp => sp.maSP, (tk, sp) => new { tenSP = sp.tenSP, tonKho = tk.TongTonKho })
                .OrderBy(x => x.tonKho)
                .Take(10)
                .ToList();

            // Thuốc sắp hết hạn (HSD <= 60 ngày)
            var now = DateTime.Now;
            var limit = now.AddDays(60);

            // BƯỚC 1: Xử lý dữ liệu TonKho để lấy HSD sớm nhất (CHƯA .ToList())
            var minHSDLots = db.TonKho
                .Where(tk => tk.SoLuongTon > 0 && tk.HanSD <= limit)
                .GroupBy(tk => tk.MaThuoc)
                .Select(g => new // Vẫn dùng kiểu ẩn danh, nhưng truy vấn vẫn là IQueryable
                {
                    MaSP = g.Key,
                    HanSuDung = g.Min(x => x.HanSD)
                });
            // KHÔNG SỬ DỤNG .ToList() Ở ĐÂY!

            // BƯỚC 2: Thực hiện JOIN giữa SanPham và kết quả IQueryable ở trên
            var sapHetHan = db.SanPham
                .Join(
                    minHSDLots, // Tham gia với IQueryable (vẫn trên Server)
                    sp => sp.maSP,
                    lot => lot.MaSP,
                    (sp, lot) => new
                    {
                        tenSP = sp.tenSP,
                        hanSD = lot.HanSuDung // Lấy HSD sớm nhất từ lô hàng
                    }
                )
                .OrderBy(x => x.hanSD)
                .Take(10)
                .ToList(); // CHỈ .ToList(

            // Top 5 sản phẩm bán chạy
            var topSanPham = db.ChiTietHoaDon
                .Where(d => d.Product != null)
                .GroupBy(d => new { d.MaSP, d.Product.tenSP })
                .Select(g => new { TenSP = g.Key.tenSP, SoLuongBan = g.Sum(x => (int?)x.SoLuong) ?? 0 })
                .OrderByDescending(x => x.SoLuongBan)
                .Take(5)
                .ToList();


            // =========================================================================
            // === 5. GỬI DỮ LIỆU SANG VIEW (ViewBag) ===
            // =========================================================================

            // Dữ liệu lọc và tổng quan
            ViewBag.SelectedDate = selectedDate?.ToString("yyyy-MM-dd");
            ViewBag.SelectedMonth = selectedMonth;
            ViewBag.DoanhThuHomNay = doanhThuHomNay;
            ViewBag.DoanhThuThang = doanhThuThang;
            ViewBag.DonHangHomNay = donHangHomNay;
            ViewBag.DonHangThang = donHangThang;

            // Dữ liệu biểu đồ tuần
            ViewBag.TuanLabels = nhanNgay;
            ViewBag.DoanhThuTuan = doanhThuTuan;
            ViewBag.DonHangTuan = donHangTuan;

            // Dữ liệu biểu đồ năm
            ViewBag.NamLabels = nhanThang;
            ViewBag.DoanhThuNam = doanhThuNam;
            ViewBag.DonHangNam = donHangNam;

            // Dữ liệu bảng
            ViewBag.SapHetHang = sapHetHang;
            ViewBag.SapHetHan = sapHetHan;
            ViewBag.TopSanPham = topSanPham;

            return View();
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