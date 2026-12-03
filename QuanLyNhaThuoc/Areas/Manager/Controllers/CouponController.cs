using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Manager.Controllers
{
    [Authorize(Roles ="Manager")]
    public class CouponController : Controller
    {
        // GET: Manager/Coupon
        private AppDbContext db = new AppDbContext();
        public ActionResult Index()
        {
            return View();
        }

        // GET: Tạo phiếu
        public ActionResult Create()
        {
            return View();
        }

        // POST: Tạo phiếu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Coupon model)
        {
            if (ModelState.IsValid)
            {
                db.PhieuGiamGia.Add(model);
                db.SaveChanges();
                TempData["Success"] = "Tạo phiếu giảm giá thành công!";
                return RedirectToAction("Index", "Reward", new {area = "Manager"});
            }
            return View(model);
        }
    }
}