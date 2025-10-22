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
    public class PromotionController : Controller
    {
        // GET: Admin/Promotion
        [Authorize(Roles = "Admin")]
        public ActionResult Index()
        {
            AppDbContext db = new AppDbContext();
            List<Promotion> promo = db.Promotion.ToList();
            DateTime now = DateTime.Now;
            foreach (var p in promo)
            {
                bool newStatus;

                if (now < p.NgayBatDau)
                    newStatus = false; // Chưa hiệu lực
                else if (now >= p.NgayBatDau && now <= p.NgayKetThuc)
                    newStatus = true; // Đang áp dụng
                else
                    newStatus = false; // Hết hạn

                // Nếu trạng thái mới khác với DB, cập nhật lại
                if (p.TrangThai != newStatus)
                {
                    p.TrangThai = newStatus;
                    db.Entry(p).State = System.Data.Entity.EntityState.Modified;
                }
            }

            db.SaveChanges();
            return View(promo);
        }
        [Authorize(Roles = "Admin")]
        public ActionResult Create()
        {
            AppDbContext db = new AppDbContext();
            return View();
        }

        [HttpPost]
        public ActionResult Create(Promotion promo, HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                AppDbContext db = new AppDbContext();
                var now = DateTime.Now;
                if (now < promo.NgayBatDau)
                {
                    promo.TrangThai = false; // Chưa hiệu lực
                }
                else if (now >= promo.NgayBatDau && now <= promo.NgayKetThuc)
                {
                    promo.TrangThai = true; // Đang áp dụng
                }
                else // now > NgayKetThuc
                {
                    promo.TrangThai = false; // Hết hạn
                }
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

                    promo.hinhAnh = "";
                    db.Promotion.Add(promo);
                    db.SaveChanges();

                    db = new AppDbContext();
                    Promotion pro = db.Promotion.ToList().Last();

                    var fileName = pro.MaKM.ToString() + fileExtension;
                    var path = Path.Combine(Server.MapPath("~/Images"), fileName);
                    imageFile.SaveAs(path);

                    promo.hinhAnh = fileName;
                    db.SaveChanges();

                    return RedirectToAction("Index");
                }
                else
                {
                    promo.hinhAnh = "";
                    db.Promotion.Add(promo);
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
        public ActionResult Edit()
        {
            return View();
        }
        [Authorize(Roles = "Admin")]
        public ActionResult Delete(int id)
        {
            using (var db = new AppDbContext())
            {
                var pro = db.Promotion.FirstOrDefault(m => m.MaKM == id);
                if (pro == null)
                    return HttpNotFound();
                // Xóa file ảnh nếu có
                if (!string.IsNullOrEmpty(pro.hinhAnh))
                {
                    string filePath = Path.Combine(Server.MapPath("~/Images"), pro.hinhAnh);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
                db.Promotion.Remove(pro);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}