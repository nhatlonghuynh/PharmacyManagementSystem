using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    public class WarehouseReceiptController : Controller
    {
        private readonly AppDbContext db = new AppDbContext();
        // GET: Admin/WarehouseReceipt
        [Authorize(Roles = "Admin,Manager")]
        public ActionResult Index()
        {
            var dsPhieuNhap = db.PhieuNhap
                .Include(p => p.ChiTietPhieuNhaps)
                .OrderByDescending(p => p.TrangThai == "Chờ duyệt") // True lên đầu
                .ThenByDescending(p => p.NgayLap)
                .ToList();

            return View(dsPhieuNhap);
        }

        public ActionResult Details(int id)
        {
            var phieu = db.PhieuNhap
                .Include(p => p.ChiTietPhieuNhaps.Select(ct => ct.SanPham))
                .FirstOrDefault(x => x.MaPhieuNhap == id);

            if (phieu == null) return HttpNotFound();
            return View(phieu);
        }

        // 5. DUYỆT PHIẾU (QUAN TRỌNG NHẤT) - Cập nhật tồn kho
        [HttpPost]
        public ActionResult Approve(int id)
        {
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    // Tìm phiếu nhập
                    var phieu = db.PhieuNhap.Include(p => p.ChiTietPhieuNhaps)
                                            .FirstOrDefault(x => x.MaPhieuNhap == id);

                    if (phieu == null)
                    {
                        TempData["Error"] = "Phiếu không tồn tại.";
                        return RedirectToAction("Index");
                    }

                    if (phieu.TrangThai == "Hoàn tất" || phieu.TrangThai == "Đã duyệt")
                    {
                        TempData["Warning"] = "Phiếu này đã được duyệt trước đó.";
                        return RedirectToAction("Index");
                    }

                    // A. Cập nhật thông tin duyệt
                    phieu.TrangThai = "Đã duyệt"; // Hoặc "Đã duyệt"
                    phieu.NguoiDuyet = User.Identity.Name;
                    phieu.NgayDuyet = DateTime.Now;

                    // B. Cập nhật TỒN KHO (Cộng dồn hoặc Tạo mới)
                    foreach (var item in phieu.ChiTietPhieuNhaps)
                    {
                        // Kiểm tra xem trong kho đã có lô hàng này chưa (Khớp Mã thuốc + Số lô)
                        var tonKho = db.TonKho.FirstOrDefault(t => t.MaThuoc == item.maSP && t.SoLo == item.SoLo);

                        if (tonKho != null)
                        {
                            // Đã có lô này -> Cộng thêm số lượng
                            tonKho.SoLuongTon += item.SoLuong;

                            // Cập nhật lại giá nhập mới nhất (nếu muốn tính trung bình giá thì sửa logic ở đây)
                            tonKho.GiaNhap = item.GiaNhap;
                        }
                        else
                        {
                            // Chưa có lô này -> Tạo dòng mới trong kho
                            var newInventory = new Inventory
                            {
                                MaThuoc = item.maSP,
                                SoLo = item.SoLo,
                                HanSD = item.HanSD,
                                SoLuongTon = item.SoLuong,
                                NgayNhap = phieu.NgayNhapHang,
                                GiaNhap = item.GiaNhap
                            };
                            db.TonKho.Add(newInventory);
                        }
                    }

                    // C. Cập nhật trạng thái PHIẾU ĐỀ XUẤT liên quan (Nếu có)
                    if (phieu.MaPhieuDeXuat.HasValue)
                    {
                        var phieuDeXuat = db.PhieuDeXuat.Find(phieu.MaPhieuDeXuat);
                        if (phieuDeXuat != null)
                        {
                            phieuDeXuat.TrangThai = "Đã nhập kho";
                            // Logic phụ: Nếu muốn kỹ hơn, có thể kiểm tra xem đã nhập đủ số lượng chưa
                            // Nhưng ở mức độ cơ bản, duyệt phiếu nhập coi như xong quy trình đề xuất.
                        }
                    }

                    db.SaveChanges();
                    transaction.Commit();

                    TempData["Success"] = $"Đã duyệt phiếu nhập #{id} thành công! Tồn kho đã được cập nhật.";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    TempData["Error"] = "Lỗi khi duyệt phiếu: " + ex.Message;
                }
            }

            return RedirectToAction("Index");
        }

        // 6. TỪ CHỐI PHIẾU
        [HttpPost]
        public ActionResult Reject(int id, string lyDo)
        {
            var phieu = db.PhieuNhap.Find(id);
            if (phieu != null && phieu.TrangThai == "Chờ duyệt")
            {
                phieu.TrangThai = "Đã từ chối";
                phieu.NguoiDuyet = User.Identity.Name;
                phieu.NgayDuyet = DateTime.Now;
                phieu.GhiChu += $" | Lý do từ chối: {lyDo}";

                // Lưu ý: Khi từ chối nhập kho, phiếu đề xuất vẫn giữ nguyên trạng thái "Đã duyệt" 
                // để nhân viên kho có thể sửa lại phiếu nhập khác.

                db.SaveChanges();
                TempData["Success"] = $"Đã từ chối phiếu nhập #{id}.";
            }
            else
            {
                TempData["Error"] = "Không thể từ chối phiếu này (Sai trạng thái hoặc không tồn tại).";
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}