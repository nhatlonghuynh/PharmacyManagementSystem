using DocumentFormat.OpenXml.EMMA;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using QuanLyNhaThuoc.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    public class ProductsController : Controller
    {
        // GET: Admin/Products
        [Authorize(Roles = "Admin, Manager")]
        public ActionResult Index()
        {
            using (AppDbContext db = new AppDbContext())
            {
                var list = (from p in db.SanPham
                            join c in db.DanhMuc on p.maLoai equals c.maLoai
                            join b in db.NhaCungCap on p.maNCC equals b.maNCC
                            select new ProductViewModel
                            {
                                MaSP = p.maSP,
                                TenSP = p.tenSP,
                                Anh = p.anh,
                                CachSD = p.CachSD,
                                DonVi = p.donVi,
                                CongDung = p.congDung,
                                ThanhPhan = p.thanhPhan,
                                TrangThai = p.TrangThai,
                                TenLoai = c.tenLoai,
                                TenNCC = b.tenNCC,

                                // 1. LẤY GIÁ BÁN HIỆN TẠI (Mới nhất)
                                GiaBan = db.GiaBan.Where(g => g.MaThuoc == p.maSP)
                                                  .OrderByDescending(g => g.NgayApDung)
                                                  .Select(g => g.GiaBan)
                                                  .FirstOrDefault(),

                                // 2. LẤY GIÁ NHẬP GẦN NHẤT (Mới thêm)
                                // Logic: Tìm trong chi tiết nhập, sắp xếp theo ngày nhập giảm dần
                                GiaNhap = db.ChiTietPhieuNhap.Where(ct => ct.maSP == p.maSP && ct.PhieuNhap.TrangThai == "Đã duyệt") 
                                                             .OrderByDescending(ct => ct.PhieuNhap.NgayNhapHang) // Sắp xếp ngày mới nhất lên đầu
                                                             .Select(ct => ct.GiaNhap)
                                                             .FirstOrDefault(),

                                // 3. LẤY HẠN SỬ DỤNG SỚM NHẤT (Của lô hàng còn tồn)
                                HanSD = db.TonKho.Where(t => t.MaThuoc == p.maSP && t.SoLuongTon > 0)
                                                 .OrderBy(t => t.HanSD)
                                                 .Select(t => (DateTime?)t.HanSD) 
                                                 .FirstOrDefault(),

                                // 4. TỔNG TỒN KHO
                                SoLuongTon = db.TonKho.Where(t => t.MaThuoc == p.maSP)
                                                      .Sum(t => (int?)t.SoLuongTon) ?? 0
                            }).ToList();

                return View(list);
            }
        }

        [Authorize(Roles = "Manager")]
        public ActionResult Create()
        {
            AppDbContext db = new AppDbContext();
            ViewBag.categories = db.DanhMuc.ToList();
            ViewBag.brands = db.NhaCungCap.ToList();
            return View(new ProductViewModel());
        }

        [HttpPost]
        public ActionResult Create(ProductViewModel model, HttpPostedFileBase imageFile)
        {
            AppDbContext db = new AppDbContext();

            // Kiểm tra tính hợp lệ của dữ liệu
            if (ModelState.IsValid)
            {
                try
                {
                    var product = new Products
                    {
                        tenSP = model.TenSP,
                        CachSD = model.CachSD,
                        donVi = model.DonVi,
                        congDung = model.CongDung,
                        thanhPhan = model.ThanhPhan,
                        maLoai = model.MaLoai,
                        maNCC = model.MaNCC,
                        TrangThai = "Chưa bán",
                        anh = ""
                    };

                    db.SanPham.Add(product);
                    db.SaveChanges(); // Lưu lần 1 để lấy ID

                    // Xử lý ảnh
                    if (imageFile != null && imageFile.ContentLength > 0)
                    {
                        string ext = Path.GetExtension(imageFile.FileName);
                        string fileName = product.maSP + ext;
                        string path = Path.Combine(Server.MapPath("~/Images"), fileName);
                        imageFile.SaveAs(path);

                        product.anh = fileName;
                        db.SaveChanges(); // Lưu lần 2 để cập nhật ảnh
                    }

                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    // Ghi nhận lỗi nếu có lỗi Database
                    ModelState.AddModelError("", "Lỗi lưu dữ liệu: " + ex.Message);
                }
            }

            // Nếu chạy xuống đây nghĩa là có lỗi. Load lại Dropdown để view không bị lỗi
            ViewBag.categories = db.DanhMuc.ToList();
            ViewBag.brands = db.NhaCungCap.ToList();

            // TRẢ VỀ VIEW ĐỂ HIỆN LỖI
            return View(model);
        }

        [Authorize(Roles = "Manager")]
        public ActionResult Edit(int id)
        {
            AppDbContext db = new AppDbContext();
            var p = db.SanPham.Find(id);
            if (p == null) return HttpNotFound();

            // Map từ Entity sang ViewModel
            var model = new ProductViewModel
            {
                MaSP = p.maSP,
                TenSP = p.tenSP,
                Anh = p.anh,
                CachSD = p.CachSD,
                DonVi = p.donVi,
                CongDung = p.congDung,
                ThanhPhan = p.thanhPhan,
                MaLoai = p.maLoai,
                MaNCC = p.maNCC

                // ĐÃ XÓA: Đoạn code lấy GiaBan. 
                // Vì view này chỉ sửa thông tin chung, không cần hiển thị giá.
            };

            ViewBag.categories = db.DanhMuc.ToList();
            ViewBag.brands = db.NhaCungCap.ToList();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductViewModel model, HttpPostedFileBase imageFile)
        {
            AppDbContext db = new AppDbContext();
            if (ModelState.IsValid)
            {
                var p = db.SanPham.Find(model.MaSP);
                if (p != null)
                {
                    // 1. Chỉ cập nhật thông tin sản phẩm
                    p.tenSP = model.TenSP;
                    p.CachSD = model.CachSD;
                    p.donVi = model.DonVi;
                    p.congDung = model.CongDung;
                    p.thanhPhan = model.ThanhPhan;
                    p.maLoai = model.MaLoai;
                    p.maNCC = model.MaNCC;

                    // 2. Xử lý ảnh (nếu có up mới)
                    if (imageFile != null && imageFile.ContentLength > 0)
                    {
                        string ext = Path.GetExtension(imageFile.FileName);
                        string fileName = p.maSP + ext;
                        string path = Path.Combine(Server.MapPath("~/Images"), fileName);

                        // Nếu ảnh cũ tồn tại thì xóa đi (tùy chọn, để tiết kiệm dung lượng)
                        // if (System.IO.File.Exists(path)) System.IO.File.Delete(path);

                        imageFile.SaveAs(path);
                        p.anh = fileName;
                    }

                    // ĐÃ XÓA: Đoạn logic so sánh và cập nhật GiaBan

                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }

            // Nếu lỗi validate, load lại dropdown
            ViewBag.categories = db.DanhMuc.ToList();
            ViewBag.brands = db.NhaCungCap.ToList();
            return View(model);
        }

        [Authorize(Roles = "Manager")]
        public ActionResult Delete(int id)
        {
            using (var db = new AppDbContext())
            {
                var pro = db.SanPham.FirstOrDefault(m => m.maSP == id);
                if (pro == null)
                    return HttpNotFound();
                // Xóa file ảnh nếu có
                if (!string.IsNullOrEmpty(pro.anh))
                {
                    string filePath = Path.Combine(Server.MapPath("~/Images"), pro.anh);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
                db.SanPham.Remove(pro);
                db.SaveChanges();
            }
            return RedirectToAction("Index");

        }

        [Authorize(Roles = "Manager")]
        public ActionResult ToggleStatus(int id)
        {
            using (var db = new AppDbContext())
            {
                // 1. Tìm sản phẩm
                var product = db.SanPham.Find(id);

                if (product == null)
                {
                    TempData["Error"] = "Không tìm thấy sản phẩm cần cập nhật trạng thái.";
                    return RedirectToAction("Index");
                }

                // 2. Chuyển đổi trạng thái
                if (product.TrangThai == "Đang bán")
                {
                    product.TrangThai = "Ngừng bán";
                }
                else if(product.TrangThai == "Chưa bán")
                {
                    product.TrangThai = "Đang bán";
                }
                else
                {
                    product.TrangThai = "Đang bán";
                }

                // 3. Lưu và thông báo
                db.SaveChanges();
                TempData["Success"] = $"Đã chuyển trạng thái sản phẩm '{product.tenSP}' sang '{product.TrangThai}'.";
                return RedirectToAction("Index");
            }
        }

        [Authorize(Roles = "Manager")]
        public ActionResult UpdatePrice(int id)
        {
            using (var db = new AppDbContext())
            {
                var p = db.SanPham.Find(id);
                if (p == null) return HttpNotFound();

                var history = db.GiaBan.Where(g => g.MaThuoc == id)
                                       .OrderByDescending(g => g.NgayApDung).ToList();

                decimal currentPrice = history.FirstOrDefault()?.GiaBan ?? 0;

                var model = new UpdatePriceVM
                {
                    MaSP = p.maSP,
                    TenSP = p.tenSP,
                    Anh = p.anh,
                    DonVi = p.donVi,
                    GiaHienTai = currentPrice,
                    GiaMoi = currentPrice,
                    LichSuGia = history,

                    // --- THIẾT LẬP MẶC ĐỊNH LÀ THỜI ĐIỂM HIỆN TẠI ---
                    NgayApDung = DateTime.Now
                };

                return View(model);
            }
        }

        // POST: Lưu giá mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdatePrice(UpdatePriceVM model)
        {
            using (var db = new AppDbContext())
            {
                if (ModelState.IsValid)
                {
                    // Kiểm tra trùng lặp: Nếu trùng Giá và trùng Ngày áp dụng (trong khoảng 1 phút) thì chặn
                    // Logic tùy chỉnh: Ở đây mình chỉ check trùng giá như cũ
                    var currentPrice = db.GiaBan.Where(g => g.MaThuoc == model.MaSP)
                                                .OrderByDescending(g => g.NgayApDung)
                                                .Select(g => g.GiaBan)
                                                .FirstOrDefault();

                    if (model.GiaMoi != currentPrice)
                    {
                        var newPriceRecord = new Price
                        {
                            MaThuoc = model.MaSP,
                            GiaBan = model.GiaMoi,

                            // --- SỬA LẠI: DÙNG NGÀY NGƯỜI DÙNG CHỌN ---
                            NgayApDung = model.NgayApDung
                        };

                        db.GiaBan.Add(newPriceRecord);
                        db.SaveChanges();

                        TempData["SuccessMessage"] = "Đã cập nhật giá bán mới thành công!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Giá mới trùng với giá hiện tại. Vui lòng nhập giá khác.");
                    }
                }

                // Load lại dữ liệu nếu lỗi
                var p = db.SanPham.Find(model.MaSP);
                model.TenSP = p.tenSP;
                model.Anh = p.anh;
                model.DonVi = p.donVi;
                model.LichSuGia = db.GiaBan.Where(g => g.MaThuoc == model.MaSP)
                                           .OrderByDescending(g => g.NgayApDung).ToList();

                return View(model);
            }
        }
    }
}
