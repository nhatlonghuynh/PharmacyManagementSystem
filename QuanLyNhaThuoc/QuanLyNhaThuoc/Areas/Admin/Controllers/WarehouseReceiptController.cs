using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    public class WarehouseReceiptController : Controller
    {
        // GET: Admin/WarehouseReceipt
        public ActionResult Index()
        {
            using (var db = new AppDbContext())
            {
                string currentUser = User.Identity.Name;

                // Khởi tạo truy vấn
                var query = db.PhieuNhap.AsQueryable();

                // Nếu KHÔNG PHẢI là Admin, thì lọc theo người dùng
                // (Giả sử bạn có role tên là "Admin")
                if (!User.IsInRole("Admin"))
                {
                    query = query.Where(p => p.NguoiLap == currentUser);
                }

                // Sắp xếp ngày mới nhất lên đầu
                var dsPhieuNhap = query.OrderByDescending(p => p.NgayLap).ToList();

                return View(dsPhieuNhap);
            }
        }

        public ActionResult Details(int id)
        {
            AppDbContext db = new AppDbContext();
            var phieu = db.PhieuNhap.Include("ChiTietPhieuNhaps.SanPham").FirstOrDefault(x => x.MaPhieuNhap == id);
            if (phieu == null) return HttpNotFound();
            return View(phieu);
        }

        // 5. DUYỆT PHIẾU (QUAN TRỌNG NHẤT) - Cập nhật tồn kho
        [HttpPost]
        public ActionResult Approve(int id)
        {
            AppDbContext db = new AppDbContext();
            var phieu = db.PhieuNhap.Include("ChiTietPhieuNhaps").FirstOrDefault(x => x.MaPhieuNhap == id);
            if (phieu == null || phieu.TrangThai != "Chờ duyệt")
            {
                TempData["Error"] = "Phiếu không tồn tại hoặc đã được xử lý.";
                return RedirectToAction("Index");
            }

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    // Cập nhật trạng thái phiếu
                    phieu.TrangThai = "Đã duyệt";
                    phieu.NguoiDuyet = User.Identity.Name ?? "Admin";
                    phieu.NgayDuyet = DateTime.Now;

                    // Cập nhật vào bảng Tồn Kho (Inventory)
                    foreach (var item in phieu.ChiTietPhieuNhaps)
                    {
                        var inventory = new Inventory
                        {
                            MaThuoc = item.maSP, // Map maSP sang MaThuoc
                            SoLo = item.SoLo,
                            HanSD = item.HanSD,
                            SoLuongTon = item.SoLuong, // Số lượng nhập ban đầu là tồn kho
                            NgayNhap = phieu.NgayNhapHang,
                            GiaNhap = item.GiaNhap
                        };
                        db.TonKho.Add(inventory);
                    }

                    db.SaveChanges();
                    transaction.Commit();
                    TempData["Success"] = "Duyệt phiếu thành công. Kho đã được cập nhật.";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    TempData["Error"] = "Lỗi khi duyệt: " + ex.Message;
                }
            }
            return RedirectToAction("Index");
        }

        // 6. TỪ CHỐI PHIẾU
        [HttpPost]
        public ActionResult Reject(int id, string lyDo)
        {
            AppDbContext db = new AppDbContext();
            var phieu = db.PhieuNhap.Find(id);
            if (phieu != null && phieu.TrangThai == "Chờ duyệt")
            {
                phieu.TrangThai = "Đã từ chối";
                phieu.NguoiDuyet = User.Identity.Name ?? "Admin";
                phieu.NgayDuyet = DateTime.Now;
                phieu.GhiChu += $" (Lý do từ chối: {lyDo})";

                db.SaveChanges();
                TempData["Success"] = "Đã từ chối phiếu nhập.";
            }
            else
            {
                TempData["Error"] = "Không thể từ chối phiếu này.";
            }
            return RedirectToAction("Index");
        }
    }
}