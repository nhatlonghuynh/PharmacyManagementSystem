using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models; // Đảm bảo bạn có namespace này
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;

namespace QuanLyNhaThuoc.Areas.Seller.Controllers
{
    [Authorize(Roles = "Seller")] // Hoặc role phù hợp
    public class SalesController : Controller
    {
        private AppDbContext db = new AppDbContext();

        // Hàm hỗ trợ lấy giá mới nhất
        private decimal GetLatestSellingPrice(int maSP)
        {
            var now = DateTime.Now;
            var price = db.GiaBan
                .Where(g => g.MaThuoc == maSP && g.NgayApDung <= now)
                .OrderByDescending(g => g.NgayApDung)
                .Select(g => g.GiaBan)
                .FirstOrDefault();
            return price;
        }

        // Hàm hỗ trợ lấy khuyến mãi lớn nhất đang active
        private Promotion GetActivePromotion()
        {
            var now = DateTime.Now;
            return db.KhuyenMai
                .Where(km => km.TrangThai == true && km.NgayBatDau <= now && km.NgayKetThuc >= now)
                .OrderByDescending(km => km.GiaTri)
                .FirstOrDefault();
        }

        // Action GET (Giao diện POS)
        public ActionResult POS()
        {
            // Truyền danh sách khách hàng (chỉ lấy Id và UserName)
            ViewBag.Customers = db.Users.Select(u => new { u.Id, u.UserName }).ToList();

            // Truyền danh sách sản phẩm đang bán (ID và Tên)
            ViewBag.Products = db.SanPham.Where(p => p.TrangThai == "Đang bán")
                                          .Select(p => new { p.maSP, p.tenSP }).ToList();

            return View(new POSCheckoutViewModel());
        }

        // Action POST (Xác nhận & Thanh toán)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(CartCheckOutViewModel model) // Nhận ViewModel mới
        {
            // 1. Lấy giỏ hàng từ Session
            List<CartItem> cart = Session["Cart"] as List<CartItem>;

            if (!ModelState.IsValid || cart == null || !cart.Any())
            {
                TempData["Error"] = "Lỗi giỏ hàng hoặc chưa chọn khách hàng.";
                return RedirectToAction("CheckOut", "Cart", new { area = "Seller" });
            }

            // Lấy KM chung
            var globalPromotion = GetActivePromotion();
            decimal globalDiscountPercent = globalPromotion != null ? globalPromotion.GiaTri : 0;

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    decimal tongThanhToanGoc = 0;
                    decimal diemTichDuoc = 0;
                    var detailsToSave = new List<OrderDetail>();

                    // 2. TÍNH TOÁN VÀ XÁC MINH GIÁ TỪ SESSION
                    foreach (var item in cart) // Lặp qua CartItem trong Session
                    {
                        // Tái tính toán giá bán sau KM (lấy từ CartItem.Gia là giá sau KM)
                        // Hoặc bạn có thể tính lại từ đầu như sau:
                        // decimal donGiaCoSo = GetLatestSellingPrice(item.MaSP); 
                        // decimal donGiaSauKMItem = donGiaCoSo * (1 - globalDiscountPercent / 100);

                        // Dùng giá đã tính trong giỏ hàng (CartItem.Gia) cho đơn giản và khớp với logic AddToCart
                        decimal donGiaSauKMItem = (decimal)item.Gia;
                        decimal thanhTienItem = donGiaSauKMItem * item.SoLuong;

                        tongThanhToanGoc += thanhTienItem;
                        diemTichDuoc += thanhTienItem / 1000 * 0.1M; // Tích 10%

                        detailsToSave.Add(new OrderDetail
                        {
                            MaSP = item.MaSP,
                            SoLuong = item.SoLuong,
                            DonGia = donGiaSauKMItem
                        });
                    }

                    decimal tongThanhToanCuoi = tongThanhToanGoc;

                    // 3. ÁP DỤNG COUPON
                    if (model.MaCouponManager.HasValue)
                    {
                        // Logic kiểm tra và giảm giá coupon (giữ nguyên)
                        var couponManager = db.QuanLyPhieuGiamGia
                            .Include(cm => cm.Coupon)
                            .FirstOrDefault(cm => cm.Id == model.MaCouponManager.Value &&
                                                  cm.MaKhachHang == model.MaKH &&
                                                  cm.TrangThai == "Chưa sử dụng" &&
                                                  cm.NgayHetHan >= DateTime.Now);

                        if (couponManager != null)
                        {
                            tongThanhToanCuoi -= couponManager.Coupon.GiaTriGiam;
                            if (tongThanhToanCuoi < 0) tongThanhToanCuoi = 0;
                            couponManager.TrangThai = "Đã sử dụng";
                        }
                    }

                    // 4. LƯU HÓA ĐƠN VÀ CHI TIẾT
                    var newOrder = new Order
                    {
                        MaKH = model.MaKH,
                        NgayDat = DateTime.Now,
                        TongTien = tongThanhToanCuoi,
                        TrangThai = "Hoàn tất",
                        TrangThaiThanhToan = "Đã thanh toán",
                        NgayDuyet = DateTime.Now,
                        NgayNhanHang = DateTime.Now,
                        GhiChu = "Thanh toán tại quầy POS."
                    };
                    db.HoaDon.Add(newOrder);
                    db.SaveChanges();

                    // Cập nhật liên kết MaHD cho CouponManager
                    if (model.MaCouponManager.HasValue)
                    {
                        var couponManagerToUpdate = db.QuanLyPhieuGiamGia.Find(model.MaCouponManager.Value);
                        if (couponManagerToUpdate != null)
                            couponManagerToUpdate.MaHD = newOrder.MaHD;
                    }

                    // Lưu Chi tiết
                    foreach (var detail in detailsToSave)
                    {
                        detail.MaHD = newOrder.MaHD;
                        db.ChiTietHoaDon.Add(detail);
                    }

                    // 5. CẬP NHẬT ĐIỂM THƯỞNG (Giữ nguyên logic)
                    int pointsToAdd = (int)Math.Floor(diemTichDuoc);
                    var pointsRecord = db.DiemThuong.FirstOrDefault(p => p.MaKH == model.MaKH);

                    // ... (Logic tạo mới/cập nhật điểm thưởng) ...
                    if (pointsRecord == null)
                    {
                        pointsRecord = new RedemptionPoints
                        {
                            MaKH = model.MaKH,
                            Diem = pointsToAdd,
                            TongDiemTichLuy = pointsToAdd,
                            CapDoKhachHang = "Đồng"
                        };
                        db.DiemThuong.Add(pointsRecord);
                    }
                    else
                    {
                        pointsRecord.Diem += pointsToAdd;
                        pointsRecord.TongDiemTichLuy += pointsToAdd;
                    }

                    // 6. KẾT THÚC GIAO DỊCH VÀ DỌN DẸP
                    db.SaveChanges();
                    transaction.Commit();

                    // XÓA SESSION GIỎ HÀNG SAU KHI THANH TOÁN THÀNH CÔNG
                    Session["Cart"] = null;

                    TempData["Success"] = $"Thanh toán thành công. Mã HD: {newOrder.MaHD}. Điểm tích lũy: {pointsToAdd} điểm.";
                    return RedirectToAction("Index", "Cart", new { area = "Seller" });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    TempData["Error"] = "Lỗi giao dịch: " + ex.Message;
                    return RedirectToAction("CheckOut", "Cart", new { area = "Seller" });
                }
            }
        }

    }
}