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
        [Authorize(Roles = "Admin")]
        public ActionResult Index()
        {
            AppDbContext db = new AppDbContext();
            List<Categories> categories = db.DanhMuc.ToList();
            return View(categories);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Create()
        {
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

        [Authorize(Roles = "Admin")]
        public ActionResult Delete(int id)
        {
            AppDbContext db = new AppDbContext();
            Categories Cat = db.DanhMuc.Where(c => c.maLoai == id).FirstOrDefault();
            db.DanhMuc.Remove(Cat);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}