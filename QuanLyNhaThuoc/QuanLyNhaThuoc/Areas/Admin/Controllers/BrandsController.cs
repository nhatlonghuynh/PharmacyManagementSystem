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
        [Authorize(Roles = "Admin")]
        public ActionResult Index()
        {
            AppDbContext db = new AppDbContext();
            List<Brands> brands = db.NhaCungCap.ToList();
            return View(brands);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Brands brand)
        {
            AppDbContext db = new AppDbContext();
            db.NhaCungCap.Add(brand);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            AppDbContext db = new AppDbContext();
            Brands Br = db.NhaCungCap.Where(c => c.maNCC == id).FirstOrDefault();
            return View(Br);
        }

        [HttpPost]
        public ActionResult Edit(Brands brand)
        {
            AppDbContext db = new AppDbContext();
            Brands Br = db.NhaCungCap.Where(c => c.maNCC == brand.maNCC).FirstOrDefault();
            Br.tenNCC = brand.tenNCC;
            Br.SDT = brand.SDT;
            Br.diaChi = brand.diaChi;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            AppDbContext db = new AppDbContext();
            Brands Br = db.NhaCungCap.Where(c => c.maNCC == id).FirstOrDefault();
            db.NhaCungCap.Remove(Br);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}