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
            List<Products> pro = db.Products.ToList();
            return View(pro);
        }
        [Authorize(Roles = "Admin")]
        public ActionResult Create()
        {
            AppDbContext db = new AppDbContext();
            ViewBag.categories = db.Categories.ToList();
            ViewBag.brands = db.Brands.ToList();
            return View();
        }

        [HttpPost]
        public ActionResult Create(Products product, HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                AppDbContext db = new AppDbContext();
                ViewBag.categories = db.Categories.ToList();
                ViewBag.brands = db.Brands.ToList();
                // Xử lý upload
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    if (imageFile.ContentLength > 2000000)
                    {
                        ModelState.AddModelError("Image", "Kích thước file không được lớn hơn 2MB.");
                        return View();
                    }

                    var allowedExtensions = new[] { ".jpg", ".png" };
                    var fileExtension = Path.GetExtension(imageFile.FileName).ToLower();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        ModelState.AddModelError("Image", "Chỉ chấp nhận file ảnh PNG hoặc JPG");
                        return View();
                    }

                    product.anh = "";
                    db.Products.Add(product);
                    db.SaveChanges();

                    db = new AppDbContext();
                    Products pro = db.Products.ToList().Last();

                    var fileName = pro.maSP.ToString() + fileExtension;
                    var path = Path.Combine(Server.MapPath("~/Images"), fileName);
                    imageFile.SaveAs(path);

                    pro.anh = fileName;
                    db.SaveChanges();

                    return RedirectToAction("Index");
                }
                else
                {
                    product.anh = "";
                    db.Products.Add(product);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            else
            {
                return View();
            }
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Edit(int id)
        {
            AppDbContext db = new AppDbContext();
            Products pro = db.Products.Where(m => m.maSP == id).FirstOrDefault();
            ViewBag.categories = db.Categories.ToList();
            ViewBag.brands = db.Brands.ToList();
            return View(pro);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Products product, HttpPostedFileBase imageFile)
        {
            if (!ModelState.IsValid)
            {
                using (var db = new AppDbContext())
                {
                    ViewBag.categories = db.Categories.ToList();
                    ViewBag.brands = db.Brands.ToList();
                }
                return View(product);
            }

            using (var db = new AppDbContext())
            {
                ViewBag.categories = db.Categories.ToList();
                ViewBag.brands = db.Brands.ToList();

                // Lấy sản phẩm hiện tại
                var pro = db.Products.FirstOrDefault(m => m.maSP == product.maSP);
                if (pro == null)
                    return HttpNotFound();

                // Cập nhật thông tin
                pro.tenSP = product.tenSP;
                pro.CachSD = product.CachSD;
                pro.donVi = product.donVi;
                pro.donGia = product.donGia;
                pro.hanSD = product.hanSD;
                pro.congDung = product.congDung;
                pro.thanhPhan = product.thanhPhan;
                pro.maLoai = product.maLoai;
                pro.maNCC = product.maNCC;

                // Xử lý upload ảnh
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".png" };
                    var fileExtension = Path.GetExtension(imageFile.FileName).ToLower();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        ModelState.AddModelError("Image", "Chỉ chấp nhận file ảnh PNG hoặc JPG");
                        return View(product);
                    }

                    if (imageFile.ContentLength > 2 * 1024 * 1024)
                    {
                        ModelState.AddModelError("Image", "Kích thước file không được lớn hơn 2MB.");
                        return View(product);
                    }

                    // Xóa file cũ 
                    if (!string.IsNullOrEmpty(pro.anh))
                    {
                        string oldFilePath = Path.Combine(Server.MapPath("~/Images"), pro.anh);
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }

                    // Lưu file mới
                    var fileName = pro.maSP + fileExtension;
                    var folderPath = Server.MapPath("~/Images");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    var path = Path.Combine(folderPath, fileName);
                    imageFile.SaveAs(path);

                    pro.anh = fileName;
                }

                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Delete(int id)
        {
            using (var db = new AppDbContext())
            {
                var pro = db.Products.FirstOrDefault(m => m.maSP == id);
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
                db.Products.Remove(pro);
                db.SaveChanges();
            }
            return RedirectToAction("Index");

        }
    }
}
