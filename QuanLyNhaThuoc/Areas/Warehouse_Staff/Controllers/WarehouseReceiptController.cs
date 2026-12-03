using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using QuanLyNhaThuoc.ViewModel; // Đảm bảo bạn đã có ViewModel này
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Warehouse_Staff.Controllers
{
    [Authorize(Roles = "Warehouse_Staff, Manager, Admin")]
    public class WarehouseReceiptController : Controller
    {
        private AppDbContext db = new AppDbContext();
        private readonly UserManager<AppUser> _userManager;

        public WarehouseReceiptController()
        {
            var userStore = new UserStore<AppUser>(new AppDbContext());
            _userManager = new UserManager<AppUser>(userStore);
        }

        // --- HELPER: Lấy nhân viên hiện tại ---
        private Employee GetCurrentEmployee()
        {
            var userId = User.Identity.GetUserId();
            return db.NhanVien.FirstOrDefault(e => e.AccountId == userId);
        }

        // GET: Warehouse_Staff/WarehouseReceipt
        public ActionResult Index()
        {
            // 1. Lấy thông tin nhân viên
            var currentEmp = GetCurrentEmployee();
            if (currentEmp == null)
            {
                // Nếu là Admin đăng nhập mà chưa map nhân viên -> Xem tất cả (hoặc rỗng)
                if (User.IsInRole("Admin") || User.IsInRole("Manager"))
                {
                    var allList = db.PhieuNhap.Include(p => p.NhanVienLap).OrderByDescending(p => p.NgayLap).ToList();
                    return View(allList);
                }
                return View(new List<WarehouseReceipt>());
            }

            // 2. Lọc phiếu nhập: 
            // - Nếu là Quản lý/Admin: Xem hết
            // - Nếu là Nhân viên kho: Xem phiếu MÌNH lập
            var query = db.PhieuNhap.Include(p => p.NhanVienLap).AsQueryable();

            if (!User.IsInRole("Manager") && !User.IsInRole("Admin"))
            {
                query = query.Where(p => p.MaNV_Lap == currentEmp.MaNV);
            }

            var dsPhieuNhap = query.OrderByDescending(p => p.NgayLap).ToList();
            return View(dsPhieuNhap);
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            var phieu = db.PhieuNhap
                .Include(p => p.ChiTietPhieuNhaps.Select(ct => ct.SanPham))
                .Include(p => p.NhanVienLap) // Include người lập
                .FirstOrDefault(x => x.MaPhieuNhap == id);

            if (phieu == null) return HttpNotFound();
            return View(phieu);
        }

        // =========================================================
        // AJAX: LẤY DỮ LIỆU TỪ PHIẾU ĐỀ XUẤT ĐỂ TẠO PHIẾU NHẬP
        // =========================================================

        [HttpPost]
        public ActionResult GetApprovedRequests(int nccId)
        {
            // Chỉ lấy các phiếu đề xuất "Đã duyệt" của NCC này
            var requests = db.PhieuDeXuat
                .Where(p => p.maNCC == nccId && p.TrangThai == "Đã duyệt")
                .OrderByDescending(p => p.NgayLap)
                .ToList()
                .Select(p => new {
                    p.MaPhieuDeXuat,
                    NgayLap = p.NgayLap.ToString("dd/MM/yyyy"),
                    p.NguoiLap,
                    TongTien = p.TongTienDuKien.ToString("N0")
                });

            return Json(requests);
        }

        [HttpPost]
        public ActionResult GetConsolidatedDetails(int[] requestIds)
        {
            if (requestIds == null || requestIds.Length == 0) return Json(new List<object>());

            // Lấy chi tiết của các phiếu đề xuất được chọn
            var allDetails = db.ChiTietPhieuDeXuat
                .Where(ct => requestIds.Contains(ct.MaPhieuDeXuat) && ct.SoLuongDuyet > 0)
                .Include(ct => ct.SanPham)
                .ToList();

            // Gộp các sản phẩm giống nhau lại (Group By MaSP)
            var consolidated = allDetails
                .GroupBy(ct => ct.MaSP)
                .Select(g => new {
                    MaSP = g.Key,
                    TenSP = g.First().SanPham.tenSP,
                    SoLuong = g.Sum(x => x.SoLuongDuyet), // Tổng số lượng được duyệt
                    GiaNhap = g.First().GiaDuKien // Gợi ý giá nhập = giá dự kiến
                })
                .ToList();

            return Json(consolidated);
        }

        // =========================================================
        // CREATE: TẠO PHIẾU NHẬP KHO
        // =========================================================

        public ActionResult Create()
        {
            ViewBag.MaNCC = new SelectList(db.NhaCungCap, "maNCC", "TenNCC");
            var model = new WarehouseReceiptViewModel { NgayNhapHang = DateTime.Now };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(WarehouseReceiptViewModel model)
        {
            // 1. Kiểm tra Nhân viên
            var currentEmp = GetCurrentEmployee();
            if (currentEmp == null)
            {
                ModelState.AddModelError("", "Tài khoản của bạn chưa liên kết hồ sơ Nhân Viên. Không thể lập phiếu.");
            }

            // 2. Kiểm tra tính hợp lệ
            if (ModelState.IsValid && model.ChiTiet != null && model.ChiTiet.Count > 0)
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // --- A. TẠO HEADER PHIẾU NHẬP ---
                        var phieuNhap = new WarehouseReceipt
                        {
                            NgayLap = DateTime.Now,
                            NgayNhapHang = model.NgayNhapHang,

                            // QUAN TRỌNG: Lưu MaNV thay vì tên String
                            MaNV_Lap = currentEmp.MaNV,

                            // Nếu model cũ có cột NguoiLap (string) để hiển thị nhanh thì gán thêm, nếu không thì bỏ dòng dưới
                            // NguoiLap = currentEmp.HoTen, 

                            TrangThai = "Chờ duyệt", // Mới tạo thì chờ duyệt nhập kho
                            GhiChu = $"{model.GhiChu} (Gộp từ đề xuất: {string.Join(",", model.SelectedRequestIds ?? new List<int>())})",

                            // Lưu ID phiếu đề xuất chính (để track)
                            MaPhieuDeXuat = model.SelectedRequestIds?.FirstOrDefault()
                        };

                        db.PhieuNhap.Add(phieuNhap);
                        db.SaveChanges(); // Lưu để sinh MaPhieuNhap

                        // --- B. TẠO CHI TIẾT ---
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

                        // --- C. CẬP NHẬT TRẠNG THÁI PHIẾU ĐỀ XUẤT (Optional but Recommended) ---
                        // Nếu muốn đánh dấu các phiếu đề xuất kia là "Đã nhập hàng"
                        if (model.SelectedRequestIds != null)
                        {
                            var requests = db.PhieuDeXuat.Where(r => model.SelectedRequestIds.Contains(r.MaPhieuDeXuat)).ToList();
                            foreach (var r in requests)
                            {
                                r.TrangThai = "Đã nhập kho"; // Hoặc trạng thái tương đương
                            }
                        }

                        db.SaveChanges();
                        transaction.Commit();

                        TempData["Success"] = "Lập phiếu nhập kho thành công! Vui lòng chờ duyệt.";
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", "Lỗi xử lý: " + ex.Message);
                    }
                }
            }
            else
            {
                if (model.ChiTiet == null || model.ChiTiet.Count == 0)
                    ModelState.AddModelError("", "Danh sách hàng nhập trống.");
            }

            // Load lại view khi lỗi
            ViewBag.MaNCC = new SelectList(db.NhaCungCap, "maNCC", "TenNCC", model.MaNCC);
            return View(model);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}