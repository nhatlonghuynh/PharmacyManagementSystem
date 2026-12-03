using PagedList;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Tokenizer.Symbols;

namespace QuanLyNhaThuoc.Areas.Seller_Staff.Controllers
{
    [Authorize(Roles = "Seller_Staff")]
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

            // --- BƯỚC 2: Lọc Keyword và Brand ---
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x => x.Product.tenSP.Contains(keyword));
            }

            if (SelectedBrands != null && SelectedBrands.Any())
            {
                List<int> brandIds = new List<int>();
                foreach (var b in SelectedBrands)
                {
                    if (int.TryParse(b, out int id)) brandIds.Add(id);
                }

                if (brandIds.Count > 0)
                {
                    query = query.Where(x => brandIds.Contains(x.Product.maLoai));
                }
            }

            // --- BƯỚC 3: Lấy dữ liệu về RAM (ToList) ---
            var dataList = query.OrderBy(x => x.Product.tenSP).ToList();

            // --- BƯỚC 4: Lọc Giá (Logic giữ nguyên) ---
            if (SelectedPrices != null && SelectedPrices.Any())
            {
                bool filterUnder100k = SelectedPrices.Contains("0-100000");
                bool filter100kTo500k = SelectedPrices.Contains("100000-500000");
                bool filter500kTo1M = SelectedPrices.Contains("500000-1000000");
                bool filterOver1M = SelectedPrices.Contains("1000000+");

                dataList = dataList.Where(p =>
                    (filterUnder100k && p.DonGiaCoSo < 100000) ||
                    (filter100kTo500k && p.DonGiaCoSo >= 100000 && p.DonGiaCoSo <= 500000) ||
                    (filter500kTo1M && p.DonGiaCoSo >= 500000 && p.DonGiaCoSo <= 1000000) ||
                    (filterOver1M && p.DonGiaCoSo > 1000000)
                ).ToList();
            }

            // --- BƯỚC 5: Phân trang ---
            int totalItems = dataList.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var pagedData = dataList.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            // --- BƯỚC 6: Tính toán Khuyến mãi (ĐÃ SỬA ĐỔI) ---

            // Lấy danh sách ID sản phẩm trong trang hiện tại
            var productIds = pagedData.Select(p => p.Product.maSP).ToList();

            // Lấy tất cả khuyến mãi ĐANG HOẠT ĐỘNG áp dụng cho các sản phẩm này
            // Join bảng ChiTietKhuyenMai và KhuyenMai
            var promotionsForPage = (from ct in db.ChiTietKhuyenMai
                                     join km in db.KhuyenMai on ct.MaKM equals km.MaKM
                                     where productIds.Contains(ct.maSP) // Chỉ lấy cho sp trang này
                                           && km.TrangThai == true
                                           && km.NgayBatDau <= now
                                           && km.NgayKetThuc >= now
                                     select new
                                     {
                                         ct.maSP,
                                         km.PhanTramKM,
                                         km.TienGiam
                                     }).ToList();

            // Chuẩn bị ViewBag
            var listGiaSauKM = new List<decimal>();
            var listTongGiam = new List<string>(); // Lưu chuỗi mô tả giảm giá (nếu cần) hoặc decimal tùy ý bạn
            var listDonGiaCoSo = new List<decimal>();

            foreach (var item in pagedData)
            {
                // Lọc các khuyến mãi của riêng sản phẩm này
                var productPromos = promotionsForPage.Where(x => x.maSP == item.Product.maSP).ToList();

                // Tính tổng % giảm
                decimal totalPercentDiscount = productPromos.Sum(x => x.PhanTramKM);
                // Tính tổng tiền giảm
                decimal totalMoneyDiscount = productPromos.Sum(x => x.TienGiam);

                // Áp dụng công thức: Giá sau KM = Giá gốc * (1 - %/100) - Tiền giảm
                decimal giaSauKM = item.DonGiaCoSo * (1 - totalPercentDiscount / 100) - totalMoneyDiscount;

                // Đảm bảo giá không bị âm
                if (giaSauKM < 0) giaSauKM = 0;

                listDonGiaCoSo.Add(item.DonGiaCoSo);
                listGiaSauKM.Add(giaSauKM);
                // Lưu lại tổng % để hiển thị (ví dụ: -15%)
                listTongGiam.Add(totalPercentDiscount.ToString("0"));
            }

            // Truyền dữ liệu
            ViewBag.TotalPages = totalPages;
            ViewBag.Page = page;
            ViewBag.Keyword = keyword;
            ViewBag.SelectedBrands = SelectedBrands;
            ViewBag.SelectedPrices = SelectedPrices;
            ViewBag.Categories = db.DanhMuc.Include("Styles").ToList();

            ViewBag.GiaSauKM = listGiaSauKM;
            ViewBag.TongGiam = listTongGiam; // Lưu ý: giờ cái này là List % giảm
            ViewBag.DonGiaCoSoList = listDonGiaCoSo;

            return View(pagedData.Select(p => p.Product).ToList());
        }

        public ActionResult Details(int id)
        {
            AppDbContext db = new AppDbContext();
            var now = DateTime.Now;

            var product = db.SanPham.Find(id);
            if (product == null) return HttpNotFound();

            // 1. Lấy giá bán mới nhất
            var priceRecord = db.GiaBan
                .Where(g => g.MaThuoc == id && g.NgayApDung <= now)
                .OrderByDescending(g => g.NgayApDung)
                .FirstOrDefault();

            decimal donGiaCoSo = priceRecord != null ? priceRecord.GiaBan : 0;

            // 2. Lấy hạn dùng gần nhất (Chỉ để hiển thị, KHÔNG dùng tính giá nữa)
            var nearExpiry = db.TonKho
                .Where(tk => tk.MaThuoc == id && tk.SoLuongTon > 0)
                .OrderBy(tk => tk.HanSD)
                .Select(tk => tk.HanSD)
                .FirstOrDefault();
            // --- LOGIC TÍNH TỒN KHO (CHỈ LẤY LÔ CÒN HẠN) ---
            int totalValidStock = db.TonKho
                .Where(tk => tk.MaThuoc == id
                          && tk.HanSD > now) 
                .Sum(tk => (int?)tk.SoLuongTon) ?? 0;
            // 3. Tính khuyến mãi (ĐÃ SỬA ĐỔI)
            // Tìm các khuyến mãi Active áp dụng cho sản phẩm id này
            var activePromotions = (from ct in db.ChiTietKhuyenMai
                                    join km in db.KhuyenMai on ct.MaKM equals km.MaKM
                                    where ct.maSP == id
                                       && km.TrangThai == true
                                       && km.NgayBatDau <= now
                                       && km.NgayKetThuc >= now
                                    select new { km.PhanTramKM, km.TienGiam }).ToList();

            // Tính tổng
            decimal totalPercentDiscount = activePromotions.Sum(km => km.PhanTramKM);
            decimal totalFixedDiscount = activePromotions.Sum(km => km.TienGiam);

            // Áp dụng công thức
            decimal giaSauKM = donGiaCoSo * (1 - totalPercentDiscount / 100) - totalFixedDiscount;

            if (giaSauKM < 0) giaSauKM = 0;

            // --- Truyền sang View ---
            ViewBag.GiaSauKM = giaSauKM;
            ViewBag.TongGiamPhanTram = totalPercentDiscount; // Đổi tên biến cho rõ nghĩa
            ViewBag.TongGiamTien = totalFixedDiscount;       // Thêm biến này nếu muốn hiển thị giảm bao nhiêu tiền
            ViewBag.DonGiaCoSo = donGiaCoSo;
            ViewBag.SoLuongTon = totalValidStock;

            if (nearExpiry != default(DateTime))
                ViewBag.HanSDGanNhat = nearExpiry;
            else
                ViewBag.HanSDGanNhat = null;

            return View(product);
        }
    }
}