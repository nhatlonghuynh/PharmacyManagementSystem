using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    public class PromotionController : Controller
    {
        // GET: Admin/Promotion
        [Authorize(Roles = "Admin, Manager")]
        public ActionResult Index()
        {
            AppDbContext db = new AppDbContext();
            List<Promotion> promo = db.KhuyenMai.ToList();
            DateTime now = DateTime.Now;
            foreach (var p in promo)
            {
                bool newStatus;

                if (now < p.NgayBatDau)
                    newStatus = false; // Chưa hiệu lực
                else if (now >= p.NgayBatDau && now <= p.NgayKetThuc)
                    newStatus = true; // Đang áp dụng
                else
                    newStatus = false; // Hết hạn

                // Nếu trạng thái mới khác với DB, cập nhật lại
                if (p.TrangThai != newStatus)
                {
                    p.TrangThai = newStatus;
                    db.Entry(p).State = System.Data.Entity.EntityState.Modified;
                }
            }

            db.SaveChanges();
            return View(promo);
        }

        [Authorize(Roles = "Manager")]
        public ActionResult Create()
        {
            AppDbContext db = new AppDbContext();
            return View();
        }

        [HttpPost]
        public ActionResult Create(Promotion promo)
        {
            if (ModelState.IsValid)
            {
                AppDbContext db = new AppDbContext();
                var now = DateTime.Now;

                // Xác định trạng thái khuyến mãi
                if (now < promo.NgayBatDau)
                {
                    promo.TrangThai = false; // Chưa hiệu lực
                }
                else if (now >= promo.NgayBatDau && now <= promo.NgayKetThuc)
                {
                    promo.TrangThai = true; // Đang áp dụng
                }
                else // now > NgayKetThuc
                {
                    promo.TrangThai = false; // Hết hạn
                }


                // Thêm khuyến mãi vào database
                db.KhuyenMai.Add(promo);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View();
        }

        [Authorize(Roles = "Manager")]
        public ActionResult Edit(int id)
        {
            AppDbContext db = new AppDbContext();
            Promotion promo = db.KhuyenMai.Where(m => m.MaKM == id).FirstOrDefault();
            return View(promo);
        }
        [HttpPost]
        public ActionResult Edit(Promotion promo)
        {
            using (var db = new AppDbContext())
            {
                // Lấy khuyến mãi hiện tại
                var pro = db.KhuyenMai.FirstOrDefault(m => m.MaKM == promo.MaKM);
                if (pro == null)
                    return HttpNotFound();

                // Cập nhật thông tin
                pro.TenKM = promo.TenKM;
                pro.MoTa = promo.MoTa;
                pro.PhanTramKM = promo.PhanTramKM;
                pro.TienGiam = promo.TienGiam;
                pro.NgayBatDau = promo.NgayBatDau;
                pro.NgayKetThuc = promo.NgayKetThuc;

                // Xác định trạng thái
                var now = DateTime.Now;
                if (now < promo.NgayBatDau)
                {
                    pro.TrangThai = false; // Chưa hiệu lực
                }
                else if (now >= promo.NgayBatDau && now <= promo.NgayKetThuc)
                {
                    pro.TrangThai = true; // Đang áp dụng
                }
                else // now > NgayKetThuc
                {
                    pro.TrangThai = false; // Hết hạn
                }

                // Cập nhật ngày tạo
                pro.NgayTao = DateTime.Now;

                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Manager")]
        public ActionResult Delete(int id)
        {
            using (var db = new AppDbContext())
            {
                // 1. Tìm khuyến mãi cần xóa
                var pro = db.KhuyenMai.FirstOrDefault(m => m.MaKM == id);
                if (pro == null)
                    return HttpNotFound();

                try
                {
                    // 2. Lấy danh sách các dòng áp dụng khuyến mãi (Chi tiết) liên quan đến Mã KM này
                    var listChiTiet = db.ChiTietKhuyenMai.Where(ct => ct.MaKM == id).ToList();

                    // 3. Xóa các dòng chi tiết trước (Nếu có)
                    if (listChiTiet.Count > 0)
                    {
                        db.ChiTietKhuyenMai.RemoveRange(listChiTiet);
                    }

                    // 4. Sau đó mới xóa khuyến mãi chính
                    db.KhuyenMai.Remove(pro);

                    // 5. Lưu thay đổi vào DB
                    db.SaveChanges();

                    // Thông báo thành công (nếu bạn có dùng TempData ở View Index)
                    TempData["Success"] = "Đã xóa khuyến mãi thành công!";
                }
                catch (Exception ex)
                {
                    // Bắt lỗi nếu có vấn đề database
                    TempData["Error"] = "Không thể xóa khuyến mãi. Lỗi: " + ex.Message;
                }
            }
            return RedirectToAction("Index");
        }

        // GET: Hiển thị danh sách sản phẩm để chọn cho Khuyến mãi
        public ActionResult SelectProducts(int id) // id là MaKM
        {
            AppDbContext db = new AppDbContext();
            var promotion = db.KhuyenMai.Find(id);
            if (promotion == null) return HttpNotFound();

            // 1. Lấy danh sách ID các sản phẩm ĐÃ được áp dụng khuyến mãi này trước đó
            var appliedProductIds = db.ChiTietKhuyenMai
                                      .Where(ct => ct.MaKM == id)
                                      .Select(ct => ct.maSP)
                                      .ToList();

            // 2. Lấy tất cả sản phẩm đang kinh doanh
            var allProducts = db.SanPham.Where(p => p.TrangThai != "Ngừng bán").ToList();

            // 3. Tạo ViewModel để truyền sang View (dùng ViewBag cho nhanh gọn hoặc tạo Class ViewModel riêng)
            ViewBag.Promotion = promotion;
            ViewBag.AppliedProductIds = appliedProductIds; // Để tick sẵn các checkbox đã chọn

            return View(allProducts);
        }

        // POST: Lưu danh sách sản phẩm đã chọn
        [HttpPost]
        public ActionResult UpdatePromotionProducts(int maKM, int[] selectedProducts)
        {
            AppDbContext db = new AppDbContext();
            // 1. Kiểm tra khuyến mãi tồn tại
            var promotion = db.KhuyenMai.Find(maKM);
            if (promotion == null) return HttpNotFound();

            // Xử lý trường hợp không chọn sản phẩm nào (selectedProducts là null)
            if (selectedProducts == null) selectedProducts = new int[0];

            // 2. Lấy danh sách chi tiết hiện tại trong DB
            var existingDetails = db.ChiTietKhuyenMai.Where(ct => ct.MaKM == maKM).ToList();
            var existingProductIds = existingDetails.Select(ct => ct.maSP).ToList();

            // 3. XÓA các sản phẩm đã bị bỏ tick (Có trong DB nhưng không có trong danh sách mới chọn)
            var productsToRemove = existingDetails
                                   .Where(ct => !selectedProducts.Contains(ct.maSP))
                                   .ToList();

            if (productsToRemove.Any())
            {
                db.ChiTietKhuyenMai.RemoveRange(productsToRemove);
            }

            // 4. THÊM các sản phẩm mới được tick (Có trong danh sách mới nhưng chưa có trong DB)
            var newProductIds = selectedProducts
                                .Where(id => !existingProductIds.Contains(id))
                                .ToList();

            foreach (var prodId in newProductIds)
            {
                var newDetail = new PromotionDetails
                {
                    MaKM = maKM,
                    maSP = prodId
                    // MaChiTietKM là Identity nên tự tăng
                };
                db.ChiTietKhuyenMai.Add(newDetail);
            }

            db.SaveChanges();

            TempData["Success"] = $"Đã cập nhật danh sách sản phẩm cho khuyến mãi '{promotion.TenKM}' thành công!";
            return RedirectToAction("Index"); // Hoặc quay lại trang SelectProducts
        }
    }
}