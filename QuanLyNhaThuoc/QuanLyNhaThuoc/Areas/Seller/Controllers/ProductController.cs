using PagedList;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Tokenizer.Symbols;

namespace QuanLyNhaThuoc.Areas.Seller.Controllers
{
    [Authorize(Roles = "Seller")]
    public class ProductController : Controller
    {
        // GET: Seller/Product
        public ActionResult Index(string keyword, string[] SelectedBrands, string[] SelectedPrices, int page = 1)
        {
            AppDbContext db = new AppDbContext();
            int pageSize = 6;
            var now = DateTime.Now;

            // --- BƯỚC 1: Lấy dữ liệu thô (Sản phẩm + Giá) ---
            var query = (from p in db.SanPham
                             // Left Join để lấy giá mới nhất
                         join g in db.GiaBan.Where(x => x.NgayApDung <= now) on p.maSP equals g.MaThuoc into pg
                         let priceObj = pg.OrderByDescending(x => x.NgayApDung).FirstOrDefault()
                         select new
                         {
                             Product = p,
                             DonGiaCoSo = priceObj != null ? priceObj.GiaBan : 0
                         });
            query = query.Where(x => x.Product.TrangThai == "Đang bán");
            // --- BƯỚC 2: Lọc Keyword và Brand (Lọc ngay trên SQL cho nhanh) ---
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x => x.Product.tenSP.Contains(keyword));
            }

            if (SelectedBrands != null && SelectedBrands.Any())
            {
                // Chuyển mảng string sang list int để so sánh
                List<int> brandIds = new List<int>();
                foreach (var b in SelectedBrands)
                {
                    int id;
                    if (int.TryParse(b, out id)) brandIds.Add(id);
                }

                if (brandIds.Count > 0)
                {
                    query = query.Where(x => brandIds.Contains(x.Product.maLoai));
                }
            }

            // --- BƯỚC 3: Lấy dữ liệu về RAM (ToList) ---
            // Lưu ý: Ta cần ToList trước khi lọc Giá phức tạp để tránh lỗi SQL Translation
            var dataList = query.OrderBy(x => x.Product.tenSP).ToList();

            // --- BƯỚC 4: Lọc Giá (Xử lý bằng C# thuần - FIX LỖI PredicateBuilder) ---
            if (SelectedPrices != null && SelectedPrices.Any())
            {
                bool filterUnder100k = SelectedPrices.Contains("0-100000");
                bool filter100kTo500k = SelectedPrices.Contains("100000-500000");
                bool filter500kTo1M = SelectedPrices.Contains("500000-1000000");
                bool filterOver1M = SelectedPrices.Contains("1000000+");

                // Giữ lại sản phẩm thỏa mãn ÍT NHẤT 1 điều kiện
                dataList = dataList.Where(p =>
                    (filterUnder100k && p.DonGiaCoSo < 100000) ||
                    (filter100kTo500k && p.DonGiaCoSo >= 100000 && p.DonGiaCoSo <= 500000) ||
                    (filter500kTo1M && p.DonGiaCoSo >= 500000 && p.DonGiaCoSo <= 1000000) ||
                    (filterOver1M && p.DonGiaCoSo > 1000000)
                ).ToList();
            }

            // --- BƯỚC 5: Phân trang thủ công trên List ---
            int totalItems = dataList.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // Kiểm tra page hợp lệ
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var pagedData = dataList.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            // --- BƯỚC 6: Tính toán Khuyến mãi & Hạn sử dụng cho trang hiện tại ---
            var productIds = pagedData.Select(p => p.Product.maSP).ToList();

            var nearExpiryDates = db.TonKho
                .Where(tk => productIds.Contains(tk.MaThuoc) && tk.SoLuongTon > 0)
                .GroupBy(tk => tk.MaThuoc)
                .Select(g => new { MaSP = g.Key, HanSDGanNhat = g.Min(tk => tk.HanSD) })
                .ToDictionary(x => x.MaSP, x => x.HanSDGanNhat);

            var activePromotions = db.KhuyenMai
                .Where(km => km.NgayBatDau <= now && km.NgayKetThuc >= now && km.TrangThai == true)
                .ToList();

            decimal baseDiscount = activePromotions.Sum(km => (decimal?)km.GiaTri) ?? 0;
            var limitDate = now.AddDays(60);

            // Chuẩn bị ViewBag
            var listGiaSauKM = new List<decimal>();
            var listTongGiam = new List<decimal>();
            var listDonGiaCoSo = new List<decimal>();

            foreach (var item in pagedData)
            {
                decimal currentDiscount = baseDiscount;
                DateTime expiryDate;

                if (nearExpiryDates.TryGetValue(item.Product.maSP, out expiryDate))
                {
                    if (expiryDate <= limitDate)
                    {
                        currentDiscount += 20;
                    }
                }

                if (currentDiscount > 40) currentDiscount = 40;

                decimal giaSauKM = item.DonGiaCoSo * (1 - currentDiscount / 100);

                listDonGiaCoSo.Add(item.DonGiaCoSo);
                listGiaSauKM.Add(giaSauKM);
                listTongGiam.Add(currentDiscount);
            }

            // Truyền dữ liệu
            ViewBag.TotalPages = totalPages;
            ViewBag.Page = page;
            ViewBag.Keyword = keyword;
            ViewBag.SelectedBrands = SelectedBrands;
            ViewBag.SelectedPrices = SelectedPrices;
            ViewBag.Categories = db.DanhMuc.ToList();

            ViewBag.GiaSauKM = listGiaSauKM;
            ViewBag.TongGiam = listTongGiam;
            ViewBag.DonGiaCoSoList = listDonGiaCoSo;

            return View(pagedData.Select(p => p.Product).ToList());
        }

        public ActionResult Details(int id)
        {
            AppDbContext db = new AppDbContext();
            var now = DateTime.Now;

            var product = db.SanPham.Find(id);
            if (product == null) return HttpNotFound();

            // 1. Lấy giá bán mới nhất (theo MaThuoc)
            var priceRecord = db.GiaBan
                .Where(g => g.MaThuoc == id && g.NgayApDung <= now)
                .OrderByDescending(g => g.NgayApDung)
                .FirstOrDefault();

            decimal donGiaCoSo = priceRecord != null ? priceRecord.GiaBan : 0;

            // 2. Lấy hạn dùng gần nhất (theo MaThuoc)
            var nearExpiry = db.TonKho
                .Where(tk => tk.MaThuoc == id && tk.SoLuongTon > 0)
                .OrderBy(tk => tk.HanSD)
                .Select(tk => tk.HanSD)
                .FirstOrDefault(); // Trả về DateTime.MinValue nếu không có

            // 3. Tính khuyến mãi
            var activePromotions = db.KhuyenMai
                .Where(km => km.TrangThai == true && km.NgayBatDau <= now && km.NgayKetThuc >= now)
                .ToList();

            decimal totalDiscount = activePromotions.Sum(km => (decimal?)km.GiaTri) ?? 0;

            // Nếu có hạn dùng hợp lệ và còn dưới 60 ngày
            if (nearExpiry != default(DateTime) && nearExpiry <= now.AddDays(60))
            {
                totalDiscount += 20;
            }
            if (totalDiscount > 90) totalDiscount = 90;

            decimal giaSauKM = donGiaCoSo * (1 - totalDiscount / 100);

            // --- Truyền sang View ---
            ViewBag.GiaSauKM = giaSauKM;
            ViewBag.TongGiam = totalDiscount;
            ViewBag.DonGiaCoSo = donGiaCoSo; // <-- QUAN TRỌNG: Fix lỗi NullReference ở View Details

            // Fix lỗi hiển thị ngày nếu chưa có lô
            if (nearExpiry != default(DateTime))
                ViewBag.HanSDGanNhat = nearExpiry;
            else
                ViewBag.HanSDGanNhat = null;

            return View(product);
        }
    }
}