using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;

namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    public class BrandsController : Controller
    {
        // GET: Admin/Brands
        [Authorize(Roles = "Admin, Manager")]
        public ActionResult Index()
        {
            using(var db = new AppDbContext())
            {
                var brands = db.NhaCungCap.OrderByDescending(x => x.maNCC).ToList();
                return View(brands);
            }
        }

        [Authorize(Roles = "Manager")]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Brands brand)
        {
            if (ModelState.IsValid)
            {
                using (var db = new AppDbContext())
                {
                    db.NhaCungCap.Add(brand);
                    db.SaveChanges();
                }
                TempData["Success"] = "Thêm nhà cung cấp thành công!";
                return RedirectToAction("Index");
            }
            return View(brand);
        }

        [Authorize(Roles = "Manager")]
        public ActionResult Edit(int id)
        {
            using (var db = new AppDbContext())
            {
                var brand = db.NhaCungCap.FirstOrDefault(c => c.maNCC == id);
                if (brand == null) return HttpNotFound();
                return View(brand);
            }
        }

        [HttpPost]
        public ActionResult Edit(Brands brand)
        {
            if (ModelState.IsValid)
            {
                using (var db = new AppDbContext())
                {
                    var target = db.NhaCungCap.FirstOrDefault(c => c.maNCC == brand.maNCC);
                    if (target != null)
                    {
                        // Cập nhật từng trường để tránh lỗi
                        target.tenNCC = brand.tenNCC;
                        target.diaChi = brand.diaChi;
                        target.SDT = brand.SDT;
                        target.email = brand.email;      // Mới bổ sung
                        target.QuocGia = brand.QuocGia;  // Mới bổ sung

                        db.SaveChanges();
                    }
                }
                TempData["Success"] = "Cập nhật thành công!";
                return RedirectToAction("Index");
            }
            return View(brand);
        }
        [Authorize(Roles = "Manager")]
        public ActionResult Delete(int id)
        {
            using (var db = new AppDbContext())
            {
                var brand = db.NhaCungCap.FirstOrDefault(c => c.maNCC == id);
                if (brand != null)
                {
                    // Kiểm tra xem NCC này có sản phẩm nào không trước khi xóa (Optional)
                    bool hasProducts = db.SanPham.Any(p => p.maNCC == id);
                    if (hasProducts)
                    {
                        TempData["Error"] = "Không thể xóa NCC này vì đang có sản phẩm liên quan.";
                        return RedirectToAction("Index");
                    }

                    db.NhaCungCap.Remove(brand);
                    db.SaveChanges();
                    TempData["Success"] = "Đã xóa nhà cung cấp.";
                }
            }
            return RedirectToAction("Index");
        }
    }
}