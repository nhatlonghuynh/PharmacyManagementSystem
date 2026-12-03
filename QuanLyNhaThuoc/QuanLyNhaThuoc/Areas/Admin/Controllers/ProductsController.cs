using DocumentFormat.OpenXml.EMMA;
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
    public class ProductsController : Controller
    {
        // GET: Admin/Products
        [Authorize(Roles = "Admin")]
        public ActionResult Index()
        {
            AppDbContext db = new AppDbContext();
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

                            // SỬA Ở ĐÂY: Dùng g.MaThuoc thay vì g.maSP
                            GiaBan = db.GiaBan.Where(g => g.MaThuoc == p.maSP)
                                            .OrderByDescending(g => g.NgayApDung)
                                            .Select(g => g.GiaBan)
                                            .FirstOrDefault(),

                            // SỬA Ở ĐÂY: Dùng t.MaThuoc thay vì t.maSP
                            HanSD = db.TonKho.Where(t => t.MaThuoc == p.maSP && t.SoLuongTon > 0)
                                           .OrderBy(t => t.HanSD)
                                           .Select(t => t.HanSD)
                                           .FirstOrDefault(),

                            // SỬA Ở ĐÂY
                            SoLuongTon = db.TonKho.Where(t => t.MaThuoc == p.maSP)
                                                .Sum(t => (int?)t.SoLuongTon) ?? 0
                        }).ToList();

            return View(list);
        }
        [Authorize(Roles = "Admin")]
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
            if (ModelState.IsValid)
            {
                // Map từ ViewModel sang Entity (Bảng Products)
                var product = new Products
                {
                    tenSP = model.TenSP,
                    CachSD = model.CachSD,
                    donVi = model.DonVi,
                    congDung = model.CongDung,
                    thanhPhan = model.ThanhPhan,
                    maLoai = model.MaLoai, // Lưu ID
                    maNCC = model.MaNCC,   // Lưu ID
                    TrangThai = "Đang bán",
                    anh = ""
                };

                db.SanPham.Add(product);
                db.SaveChanges();

                // Xử lý ảnh
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    // (Code upload ảnh giữ nguyên như cũ)
                    string ext = Path.GetExtension(imageFile.FileName);
                    string fileName = product.maSP + ext;
                    imageFile.SaveAs(Path.Combine(Server.MapPath("~/Images"), fileName));
                    product.anh = fileName;
                }

                // Lưu giá bán
                Price price = new Price
                {
                    MaThuoc = product.maSP, // SỬA: Gán vào MaThuoc
                    GiaBan = model.GiaBan,
                    NgayApDung = DateTime.Now
                };
                db.GiaBan.Add(price);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            // Nếu lỗi thì load lại dropdown
            ViewBag.categories = db.DanhMuc.ToList();
            ViewBag.brands = db.NhaCungCap.ToList();
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Edit(int id)
        {
            AppDbContext db = new AppDbContext();
            var p = db.SanPham.Find(id);
            if (p == null) return HttpNotFound();

            // Map từ Entity sang ViewModel để hiển thị lên Form
            var model = new ProductViewModel
            {
                MaSP = p.maSP,
                TenSP = p.tenSP,
                Anh = p.anh,
                CachSD = p.CachSD,
                DonVi = p.donVi,
                CongDung = p.congDung,
                ThanhPhan = p.thanhPhan,
                MaLoai = p.maLoai, // Quan trọng cho dropdown chọn đúng
                MaNCC = p.maNCC,   // Quan trọng cho dropdown chọn đúng

                // Lấy giá hiện tại
                GiaBan = db.GiaBan.Where(g => g.MaThuoc == p.maSP)
                                  .OrderByDescending(g => g.NgayApDung)
                                  .Select(g => g.GiaBan)
                                  .FirstOrDefault()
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
                    // Cập nhật thông tin
                    p.tenSP = model.TenSP;
                    p.CachSD = model.CachSD;
                    p.donVi = model.DonVi;
                    p.congDung = model.CongDung;
                    p.thanhPhan = model.ThanhPhan;
                    p.maLoai = model.MaLoai;
                    p.maNCC = model.MaNCC;

                    // Xử lý ảnh (nếu có up mới)
                    if (imageFile != null && imageFile.ContentLength > 0)
                    {
                        // Code xử lý ảnh...
                        string ext = Path.GetExtension(imageFile.FileName);
                        string fileName = p.maSP + ext;
                        imageFile.SaveAs(Path.Combine(Server.MapPath("~/Images"), fileName));
                        p.anh = fileName;
                    }

                    // Xử lý giá: Nếu giá thay đổi thì thêm dòng mới
                    var currentPrice = db.GiaBan.Where(g => g.MaThuoc == model.MaSP)
                         .OrderByDescending(g => g.NgayApDung)
                         .Select(g => g.GiaBan).FirstOrDefault();

                    if (model.GiaBan != currentPrice)
                    {
                        db.GiaBan.Add(new Price
                        {
                            MaThuoc = model.MaSP, // SỬA: Gán vào MaThuoc
                            GiaBan = model.GiaBan,
                            NgayApDung = DateTime.Now
                        });
                    }

                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }

            ViewBag.categories = db.DanhMuc.ToList();
            ViewBag.brands = db.NhaCungCap.ToList();
            return View(model);
        }

        [Authorize(Roles = "Admin")]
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
    }
}
