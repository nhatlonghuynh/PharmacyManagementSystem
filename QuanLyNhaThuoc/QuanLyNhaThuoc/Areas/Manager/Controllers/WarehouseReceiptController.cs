using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Manager.Controllers
{
    [Authorize(Roles = "Manager")]
    public class WarehouseReceiptController : Controller
    {
        // GET: Manager/WarehouseReceipt
        private readonly UserManager<AppUser> _userManager;

        public WarehouseReceiptController()
        {
            var userStore = new UserStore<AppUser>(new AppDbContext());
            _userManager = new UserManager<AppUser>(userStore);
        }

        public ActionResult Index()
        {
            using (var db = new AppDbContext())
            {
                var userId = User.Identity.GetUserId(); // lấy ID hiện tại
                var user = _userManager.FindById(userId);
                // 1. Lấy tên đăng nhập hiện tại (Email hoặc Username tùy cấu hình)
                // Lưu ý: Giá trị này phải khớp với cách bạn lưu ở hàm Create
                string currentUser = user.Name;

                // 2. Truy vấn và Lọc dữ liệu
                var dsPhieuNhap = db.PhieuNhap
                    // Chỉ lấy phiếu mà NguoiLap trùng với User đang đăng nhập
                    .Where(p => p.NguoiLap == currentUser)
                    .OrderByDescending(p => p.NgayLap)
                    .ToList();

                // 3. Trả về View
                return View(dsPhieuNhap);
            }
        }

        public ActionResult Details(int? id) 
        {
            AppDbContext db = new AppDbContext();
            var phieu = db.PhieuNhap.Include("ChiTietPhieuNhaps.SanPham").FirstOrDefault(x => x.MaPhieuNhap == id);
            if (phieu == null) return HttpNotFound();
            return View(phieu);
        }

        public ActionResult Create()
        {
            AppDbContext db = new AppDbContext();
            ViewBag.Products = db.SanPham.Select(p => new { p.maSP, p.tenSP }).ToList();
            return View(new WarehouseReceiptViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(WarehouseReceiptViewModel model)
        {
            AppDbContext db = new AppDbContext();
            var userId = User.Identity.GetUserId(); // lấy ID hiện tại
            var user = _userManager.FindById(userId);
            if (ModelState.IsValid && model.ChiTiet != null && model.ChiTiet.Count > 0)
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // A. Lưu Master (Phiếu nhập)
                        var phieuNhap = new WarehouseReceipt
                        {
                            NgayLap = DateTime.Now,
                            NgayNhapHang = model.NgayNhapHang,
                            NguoiLap = user.Name, // Lấy user hiện tại
                            TrangThai = "Chờ duyệt",
                            GhiChu = model.GhiChu
                        };
                        db.PhieuNhap.Add(phieuNhap);
                        db.SaveChanges(); // Lưu để lấy MaPhieuNhap

                        // B. Lưu Detail (Chi tiết)
                        foreach (var item in model.ChiTiet)
                        {
                            var chiTiet = new WarehouseReceiptDetail
                            {
                                MaPhieuNhap = phieuNhap.MaPhieuNhap,
                                maSP = item.MaSP,
                                SoLo = item.SoLo,
                                HanSD = item.HanSD,
                                SoLuong = item.SoLuong,
                                GiaNhap = item.GiaNhap,
                                ThanhTien = item.SoLuong * item.GiaNhap
                            };
                            db.ChiTietPhieuNhap.Add(chiTiet);
                        }
                        db.SaveChanges();

                        transaction.Commit();
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", "Lỗi lưu phiếu: " + ex.Message);
                    }
                }
            }
            else
            {
                if (model.ChiTiet == null || model.ChiTiet.Count == 0)
                    ModelState.AddModelError("", "Vui lòng nhập ít nhất 1 sản phẩm.");
            }

            // Load lại danh sách SP nếu lỗi
            ViewBag.Products = db.SanPham.Select(p => new { p.maSP, p.tenSP }).ToList();
            return View(model);
        }
    }
}