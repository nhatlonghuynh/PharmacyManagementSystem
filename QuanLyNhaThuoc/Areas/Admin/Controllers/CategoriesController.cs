using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    public class CategoriesController : Controller
    {
        // GET: Admin/Categories
        [Authorize(Roles = "Admin, Manager")]
        public ActionResult Index()
        {
            AppDbContext db = new AppDbContext();
            List<Categories> categories = db.DanhMuc.Include("Styles").ToList();
            return View(categories);
        }

        [Authorize(Roles = "Manager")]
        public ActionResult Create()
        {
            AppDbContext db = new AppDbContext();
            ViewBag.MaLoaiDanhMuc = new SelectList(db.LoaiDanhMuc, "MaLoaiDanhMuc", "TenLoaiDanhMuc");
            return View();
        }

        [HttpPost]
        public ActionResult Create(Categories Cat)
        {
            AppDbContext db = new AppDbContext();
            db.DanhMuc.Add(Cat);
            db.SaveChanges();
            return RedirectToAction("Index"); 
        }

        [Authorize(Roles = "Manager")]
        public ActionResult Delete(int id)
        {
            AppDbContext db = new AppDbContext();
            Categories Cat = db.DanhMuc.Where(c => c.maLoai == id).FirstOrDefault();
            db.DanhMuc.Remove(Cat);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Manager")]
        public ActionResult Edit(int id)
        {
            using (var db = new AppDbContext())
            {
                var category = db.DanhMuc.Find(id);
                if (category == null)
                {
                    return HttpNotFound();
                }

                // --- SỬA LẠI ĐOẠN NÀY ---
                // 1. Lấy dữ liệu ra List trước (Để lưu vào RAM)
                var listLoaiDanhMuc = db.LoaiDanhMuc.ToList();

                // 2. Sau đó mới đưa List này vào SelectList
                ViewBag.MaLoaiDanhMuc = new SelectList(listLoaiDanhMuc, "MaLoaiDanhMuc", "TenLoaiDanhMuc", category.MaLoaiDanhMuc);
                // ------------------------

                return View(category);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Manager")]
        public ActionResult Edit(Categories model)
        {
            if (ModelState.IsValid)
            {
                using (var db = new AppDbContext())
                {
                    var dbEntry = db.DanhMuc.Find(model.maLoai);
                    if (dbEntry != null)
                    {
                        // Cập nhật dữ liệu
                        dbEntry.tenLoai = model.tenLoai;
                        dbEntry.MaLoaiDanhMuc = model.MaLoaiDanhMuc;

                        db.SaveChanges();
                        TempData["Success"] = "Cập nhật danh mục thành công!";
                        return RedirectToAction("Index");
                    }
                }
            }

            // Nếu lỗi validate, cần load lại ViewBag để Dropdown không bị lỗi null
            using (var db = new AppDbContext())
            {
                // Phải dùng .ToList() ở đây nữa
                var listLoaiDanhMuc = db.LoaiDanhMuc.ToList();

                ViewBag.MaLoaiDanhMuc = new SelectList(listLoaiDanhMuc, "MaLoaiDanhMuc", "TenLoaiDanhMuc", model.MaLoaiDanhMuc);
            }
            return View(model);
        }
    }
}