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
    public class PromotionController : Controller
    {
        // GET: Admin/Promotion
        [Authorize(Roles = "Admin")]
        public ActionResult Index()
        {
            AppDbContext db = new AppDbContext();
            List<Promotion> promo = db.KhuyenMai.ToList();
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
        public ActionResult Create(Promotion promo)
        {
            if (ModelState.IsValid)
            {
                AppDbContext db = new AppDbContext();
                var now = DateTime.Now;

                // Xác định trạng thái khuyến mãi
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


                // Thêm khuyến mãi vào database
                db.KhuyenMai.Add(promo);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View();
        }
        [Authorize(Roles = "Admin")]
        public ActionResult Edit(int id)
        {
            AppDbContext db = new AppDbContext();
            Promotion promo = db.KhuyenMai.Where(m => m.MaKM == id).FirstOrDefault();
            return View(promo);
        }
        [HttpPost]
        public ActionResult Edit(Promotion promo)
        {
            using (var db = new AppDbContext())
            {
                // Lấy khuyến mãi hiện tại
                var pro = db.KhuyenMai.FirstOrDefault(m => m.MaKM == promo.MaKM);
                if (pro == null)
                    return HttpNotFound();

                // Cập nhật thông tin
                pro.TenKM = promo.TenKM;
                pro.MoTa = promo.MoTa;
                pro.GiaTri = promo.GiaTri;
                pro.NgayBatDau = promo.NgayBatDau;
                pro.NgayKetThuc = promo.NgayKetThuc;

                // Xác định trạng thái
                var now = DateTime.Now;
                if (now < promo.NgayBatDau)
                {
                    pro.TrangThai = false; // Chưa hiệu lực
                }
                else if (now >= promo.NgayBatDau && now <= promo.NgayKetThuc)
                {
                    pro.TrangThai = true; // Đang áp dụng
                }
                else // now > NgayKetThuc
                {
                    pro.TrangThai = false; // Hết hạn
                }

                // Cập nhật ngày tạo
                pro.NgayTao = DateTime.Now;

                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        public ActionResult Delete(int id)
        {
            using (var db = new AppDbContext())
            {
                var pro = db.KhuyenMai.FirstOrDefault(m => m.MaKM == id);
                if (pro == null)
                    return HttpNotFound();

                db.KhuyenMai.Remove(pro);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }

    
}