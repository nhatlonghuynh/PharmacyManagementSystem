using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Warehouse_Staff.Controllers
{
    public class InventoryController : Controller
    {
        // GET: Warehouse_Staff/Inventory
        [Authorize(Roles = "Manager, Warehouse_Staff")]
        public ActionResult Index()
        {
            AppDbContext db = new AppDbContext();
            var model = new InventoryDashboardViewModel();
            var now = DateTime.Now;
            var warningDate = now.AddDays(90); // Cảnh báo trước 90 ngày (3 tháng)
            int minStockThreshold = 20; // Cảnh báo khi tồn dưới 10

            // 1. LẤY DANH SÁCH LÔ SẮP HẾT HẠN (Có tồn > 0)
            // Sắp xếp: Hạn gần nhất lên đầu
            model.ListSapHetHan = db.TonKho
                .Where(t => t.HanSD <= warningDate && t.SoLuongTon > 0)
                .Select(t => new InventoryItemViewModel
                {
                    Id = t.Id,
                    MaSP = t.MaThuoc,
                    TenSP = t.SanPham.tenSP,
                    Anh = t.SanPham.anh,
                    SoLo = t.SoLo,
                    HanSD = t.HanSD,
                    SoLuongTon = t.SoLuongTon,
                    DonVi = t.SanPham.donVi,
                    SoNgayConLai = DbFunctions.DiffDays(now, t.HanSD) ?? 0
                })
                .OrderBy(t => t.HanSD)
                .ToList();

            // 2. LẤY DANH SÁCH SẢN PHẨM TỒN KHO THẤP
            // Phải Group By theo Sản phẩm (vì 1 sp có thể có nhiều lô)
            var lowStockQuery = db.TonKho
                .GroupBy(t => new { t.MaThuoc, t.SanPham.tenSP, t.SanPham.anh, t.SanPham.donVi })
                .Select(g => new
                {
                    MaSP = g.Key.MaThuoc,
                    TenSP = g.Key.tenSP,
                    Anh = g.Key.anh,
                    DonVi = g.Key.donVi,
                    TongTon = g.Sum(x => x.SoLuongTon)
                })
                .Where(x => x.TongTon <= minStockThreshold)
                .OrderBy(x => x.TongTon)
                .ToList();

            model.ListTonKhoThap = lowStockQuery.Select(x => new InventoryItemViewModel
            {
                MaSP = x.MaSP,
                TenSP = x.TenSP,
                Anh = x.Anh,
                DonVi = x.DonVi,
                SoLuongTon = x.TongTon
            }).ToList();

            // 3. THỐNG KÊ TỔNG QUAN
            model.TongSanPham = db.SanPham.Count(p => p.TrangThai == "Đang bán");
            model.TongGiaTriKho = db.TonKho.Sum(t => (decimal?)(t.SoLuongTon * t.GiaNhap)) ?? 0;
            model.SoLoSapHetHan = model.ListSapHetHan.Count;
            model.SoSanPhamCanNhap = model.ListTonKhoThap.Count;

            return View(model);
        }

        // AJAX: Cập nhật kiểm kê nhanh (Sửa số lượng thực tế)
        [HttpPost]
        public ActionResult QuickUpdateStock(int id, int actualQty)
        {
            AppDbContext db = new AppDbContext();
            try
            {
                var item = db.TonKho.Find(id);
                if (item == null) return Json(new { success = false, message = "Không tìm thấy lô hàng." });

                // Ghi log kiểm kê nếu cần thiết (tạo bảng KiemKeRieng)
                // Ở đây cập nhật trực tiếp cho nhanh
                item.SoLuongTon = actualQty;
                db.SaveChanges();

                return Json(new { success = true, message = "Đã cập nhật tồn kho thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}