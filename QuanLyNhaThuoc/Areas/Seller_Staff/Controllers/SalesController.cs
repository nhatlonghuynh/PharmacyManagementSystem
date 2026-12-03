using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using QuanLyNhaThuoc.ViewModel; // Namespace chứa các ViewModel (POSCheckoutViewModel, CartCheckOutViewModel...)
using Rotativa;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Seller_Staff.Controllers
{
    // Chỉ cho phép Nhân viên bán hàng, Quản lý hoặc Admin truy cập
    [Authorize(Roles = "Seller_Staff, Manager, Admin")]
    public class SalesController : Controller
    {
        private AppDbContext db = new AppDbContext();
        private readonly UserManager<AppUser> _userManager;

        public SalesController()
        {
            var userStore = new UserStore<AppUser>(new AppDbContext());
            _userManager = new UserManager<AppUser>(userStore);
        }

        // =========================================================================
        // 1. GIAO DIỆN BÁN HÀNG (POS)
        // =========================================================================
        public ActionResult POS()
        {
            // LẤY DANH SÁCH KHÁCH HÀNG TỪ BẢNG 'KHACHHANG' (Mới)
            // Chọn ra MaKH (int) và chuỗi hiển thị
            ViewBag.Customers = db.KhachHang
                .Select(c => new
                {
                    MaKH = c.MaKH,
                    Info = c.HoTen + " - " + c.SoDienThoai + " (" + c.DiemTichLuy + " điểm)"
                })
                .ToList();

            // Lấy danh sách sản phẩm đang bán
            ViewBag.Products = db.SanPham
                .Where(p => p.TrangThai == "Đang bán")
                .Select(p => new { p.maSP, p.tenSP, p.donVi })
                .ToList();

            return View(new POSCheckoutViewModel());
        }

        // =========================================================================
        // 2. XỬ LÝ THANH TOÁN (CHECKOUT)
        // =========================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(CartCheckOutViewModel model)
        {
            // --- BƯỚC 1: XÁC ĐỊNH NHÂN VIÊN ĐANG BÁN ---
            var currentUserId = User.Identity.GetUserId(); // Lấy ID từ Identity (String)

            // Tìm trong bảng NhanVien xem tài khoản này thuộc về ai
            var currentEmployee = db.NhanVien.FirstOrDefault(nv => nv.AccountId == currentUserId);

            if (currentEmployee == null)
            {
                TempData["Error"] = "Lỗi: Tài khoản đăng nhập hiện tại chưa được liên kết với hồ sơ Nhân Viên. Vui lòng liên hệ Admin.";
                return RedirectToAction("CheckOut", "Cart", new { area = "Seller_Staff" });
            }

            // --- BƯỚC 2: KIỂM TRA GIỎ HÀNG ---
            List<CartItem> cart = Session["Cart"] as List<CartItem>;
            if (cart == null || !cart.Any())
            {
                TempData["Error"] = "Giỏ hàng trống!";
                return RedirectToAction("CheckOut", "Cart", new { area = "Seller_Staff" });
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Dữ liệu hóa đơn không hợp lệ (Chưa chọn khách hàng?).";
                return RedirectToAction("CheckOut", "Cart", new { area = "Seller_Staff" });
            }

            // --- BƯỚC 3: BẮT ĐẦU GIAO DỊCH (TRANSACTION) ---
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var now = DateTime.Now;
                    decimal tongThanhToanGoc = 0;
                    decimal diemTichDuoc = 0;
                    var detailsToSave = new List<OrderDetail>();

                    // --- VÒNG LẶP XỬ LÝ TỪNG SẢN PHẨM ---
                    foreach (var item in cart)
                    {
                        // A. TRỪ TỒN KHO (FEFO: Hết hạn trước xuất trước)
                        var batches = db.TonKho
                            .Where(tk => tk.MaThuoc == item.MaSP && tk.SoLuongTon > 0)
                            .OrderBy(tk => tk.HanSD) // Xếp theo hạn sử dụng tăng dần
                            .ToList();

                        int totalStock = batches.Sum(x => x.SoLuongTon);
                        if (totalStock < item.SoLuong)
                        {
                            throw new Exception($"Sản phẩm '{item.TenSP}' không đủ hàng (Kho còn: {totalStock}).");
                        }

                        // Thực hiện trừ
                        int qtyNeed = item.SoLuong;
                        foreach (var batch in batches)
                        {
                            if (qtyNeed <= 0) break;

                            if (batch.SoLuongTon >= qtyNeed)
                            {
                                batch.SoLuongTon -= qtyNeed; // Lô này đủ, trừ xong thoát
                                qtyNeed = 0;
                            }
                            else
                            {
                                qtyNeed -= batch.SoLuongTon; // Lô này thiếu, trừ hết lô rồi qua lô sau
                                batch.SoLuongTon = 0;
                            }
                        }

                        // B. TÍNH GIÁ BÁN (Lấy giá áp dụng gần nhất)
                        var giaBanObj = db.GiaBan
                            .Where(g => g.MaThuoc == item.MaSP && g.NgayApDung <= now)
                            .OrderByDescending(g => g.NgayApDung)
                            .FirstOrDefault();

                        decimal donGiaCoSo = giaBanObj != null ? giaBanObj.GiaBan : 0;

                        // C. TÍNH KHUYẾN MÃI (Cộng dồn các chương trình đang chạy)
                        var activePromos = (from ct in db.ChiTietKhuyenMai
                                            join km in db.KhuyenMai on ct.MaKM equals km.MaKM
                                            where ct.maSP == item.MaSP
                                               && km.TrangThai == true
                                               && km.NgayBatDau <= now
                                               && km.NgayKetThuc >= now
                                            select new { km.PhanTramKM, km.TienGiam }).ToList();

                        decimal tongPhanTram = activePromos.Sum(x => x.PhanTramKM);
                        decimal tongTienGiam = activePromos.Sum(x => x.TienGiam);

                        decimal giaSauKM = donGiaCoSo * (1 - tongPhanTram / 100) - tongTienGiam;
                        if (giaSauKM < 0) giaSauKM = 0;

                        // D. TÍNH TỔNG TIỀN & ĐIỂM
                        decimal thanhTienDong = giaSauKM * item.SoLuong;
                        tongThanhToanGoc += thanhTienDong;

                        // Ví dụ: 10.000 VNĐ = 1 điểm (Logic tùy bạn chỉnh)
                        diemTichDuoc += (thanhTienDong / 10000);

                        // Thêm vào list chi tiết để lưu sau
                        detailsToSave.Add(new OrderDetail
                        {
                            MaSP = item.MaSP,
                            SoLuong = item.SoLuong,
                            DonGia = giaSauKM,
                            // ThanhTien là thuộc tính tính toán (NotMapped) hoặc computed column nên không cần gán
                        });
                    }

                    decimal tongThanhToanCuoi = tongThanhToanGoc;

                    // --- BƯỚC 4: XỬ LÝ COUPON (MÃ GIẢM GIÁ) ---
                    if (model.MaCouponManager.HasValue)
                    {
                        var couponRecord = db.QuanLyPhieuGiamGia
                            .Include("Coupon")
                            .FirstOrDefault(c => c.Id == model.MaCouponManager.Value);

                        // Kiểm tra tính hợp lệ: Phải tồn tại, chưa dùng, và phải CỦA KHÁCH HÀNG NÀY
                        if (couponRecord != null
                            && couponRecord.TrangThai != "Đã sử dụng"
                            && couponRecord.MaKhachHang == model.MaKH)
                        {
                            tongThanhToanCuoi -= couponRecord.Coupon.GiaTriGiam;
                            if (tongThanhToanCuoi < 0) tongThanhToanCuoi = 0;

                            // Đánh dấu đã dùng (sẽ cập nhật MaHD sau khi tạo Order)
                            couponRecord.TrangThai = "Đã sử dụng";
                        }
                    }

                    // --- BƯỚC 5: TẠO HÓA ĐƠN (ORDER) ---
                    var newOrder = new Order
                    {
                        MaKH = model.MaKH,          // ID Khách hàng (Int)
                        MaNV = currentEmployee.MaNV, // ID Nhân viên (Int)
                        NgayDat = DateTime.Now,
                        TongTien = tongThanhToanCuoi,
                        TrangThai = "Hoàn tất",
                        TrangThaiThanhToan = "Đã thanh toán",
                        NguoiDuyet = currentEmployee.HoTen, // Lưu tên NV để tra cứu nhanh
                        NgayDuyet = DateTime.Now,
                        NgayNhanHang = DateTime.Now,
                        GhiChu = "Bán tại quầy (POS)"
                    };

                    db.HoaDon.Add(newOrder);
                    db.SaveChanges(); // Lưu ngay để lấy MaHD

                    // Cập nhật MaHD vào Coupon (nếu có dùng)
                    if (model.MaCouponManager.HasValue)
                    {
                        var cp = db.QuanLyPhieuGiamGia.Find(model.MaCouponManager.Value);
                        if (cp != null) cp.MaHD = newOrder.MaHD;
                    }

                    // --- BƯỚC 6: LƯU CHI TIẾT HÓA ĐƠN ---
                    foreach (var det in detailsToSave)
                    {
                        det.MaHD = newOrder.MaHD;
                        db.ChiTietHoaDon.Add(det);
                    }

                    // --- BƯỚC 7: CỘNG ĐIỂM CHO KHÁCH HÀNG ---
                    int diemCong = (int)Math.Floor(diemTichDuoc);
                    var khachHang = db.KhachHang.Find(model.MaKH);
                    if (khachHang != null)
                    {
                        khachHang.DiemTichLuy += diemCong;
                        // Logic thăng hạng (Ví dụ)
                        if (khachHang.DiemTichLuy > 1000) khachHang.CapDothanhVien = "Vàng";
                        else if (khachHang.DiemTichLuy > 500) khachHang.CapDothanhVien = "Bạc";
                    }

                    // --- BƯỚC 8: HOÀN TẤT (COMMIT) ---
                    db.SaveChanges();
                    transaction.Commit();

                    // Xóa giỏ hàng
                    Session["Cart"] = null;

                    TempData["Success"] = $"Thanh toán thành công đơn hàng #{newOrder.MaHD}";
                    return RedirectToAction("OrderSuccess", new { id = newOrder.MaHD, area = "Seller_Staff" });
                }
                catch (Exception ex)
                {
                    // Gặp lỗi -> Hoàn tác mọi thay đổi DB
                    transaction.Rollback();
                    TempData["Error"] = "Giao dịch thất bại: " + ex.Message;
                    return RedirectToAction("CheckOut", "Cart", new { area = "Seller_Staff" });
                }
            }
        }

        // =========================================================================
        // 3. TRANG THÔNG BÁO THÀNH CÔNG
        // =========================================================================
        public ActionResult OrderSuccess(int id)
        {
            return View(id);
        }

        // =========================================================================
        // 4. IN HÓA ĐƠN (PDF)
        // =========================================================================
        public ActionResult PrintInvoice(int id)
        {
            // Tạo context mới để đảm bảo dữ liệu tươi mới
            using (var newDb = new AppDbContext())
            {
                var order = newDb.HoaDon
                    .Include(o => o.OrderDetails.Select(od => od.Product)) // Lấy chi tiết & tên SP
                    .Include(o => o.Customer)  // Lấy thông tin khách
                    .Include(o => o.Employee)  // Lấy thông tin nhân viên
                    .FirstOrDefault(o => o.MaHD == id);

                if (order == null)
                {
                    return HttpNotFound("Không tìm thấy hóa đơn này.");
                }

                // Trả về file PDF (Sử dụng View 'InvoiceTemplate.cshtml')
                return new ViewAsPdf("InvoiceTemplate", order)
                {
                    FileName = $"HoaDon_{id}_{DateTime.Now:yyyyMMdd_HHmm}.pdf",
                    PageSize = Rotativa.Options.Size.A4,
                    PageOrientation = Rotativa.Options.Orientation.Portrait,
                    PageMargins = new Rotativa.Options.Margins(10, 10, 10, 10)
                };
            }
        }
    }
}