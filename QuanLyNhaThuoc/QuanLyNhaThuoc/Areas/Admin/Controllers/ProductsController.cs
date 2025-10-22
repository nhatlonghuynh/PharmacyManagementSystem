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
        public ActionResult Index()
        {
            AppDbContext db = new AppDbContext();
            List<Products> pro = db.Products.ToList();
            return View(pro);
        }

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
    }
}
