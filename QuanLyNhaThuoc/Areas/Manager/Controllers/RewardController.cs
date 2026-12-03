using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Manager.Controllers
{
    [Authorize(Roles = "Manager")]
    public class RewardController : Controller
    {
        // GET: Manager/Reward
        private AppDbContext db = new AppDbContext();

        public ActionResult Index()
        {
            // Include bảng Coupon để hiển thị tên phiếu nếu có
            var list = db.QuaThuong.Include("Coupon").ToList();
            return View(list);
        }

        // GET: Tạo quà
        public ActionResult Create()
        {
            // Lấy danh sách Coupon để đổ vào Dropdown
            ViewBag.Coupons = new SelectList(db.PhieuGiamGia, "Id", "TenPhieu");
            return View();
        }

        // POST: Tạo quà
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ItemReward model, HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                // 1. Xử lý ảnh (nếu có)
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    string ext = Path.GetExtension(imageFile.FileName);
                    string fileName = "Reward_" + System.DateTime.Now.Ticks + ext;
                    string path = Path.Combine(Server.MapPath("~/Images/Rewards"), fileName);

                    // Tạo thư mục nếu chưa có
                    if (!Directory.Exists(Server.MapPath("~/Images/Rewards")))
                        Directory.CreateDirectory(Server.MapPath("~/Images/Rewards"));

                    imageFile.SaveAs(path);
                    model.HinhAnh = fileName;
                }
                else
                {
                    model.HinhAnh = "default_gift.png"; // Ảnh mặc định
                }

                // 2. Lưu dữ liệu
                // Lưu ý: Nếu user chọn "Không áp dụng" ở Dropdown, model.MaPhieuGiamGia sẽ tự là null
                db.QuaThuong.Add(model);
                db.SaveChanges();

                TempData["Success"] = "Tạo quà thưởng thành công!";
                return RedirectToAction("Index");
            }

            // Nếu lỗi, load lại dropdown
            ViewBag.Coupons = new SelectList(db.PhieuGiamGia, "Id", "TenPhieu", model.MaPhieuGiamGia);
            return View(model);
        }

        public ActionResult Edit(int id)
        {
            var item = db.QuaThuong.Find(id);
            if (item == null) return HttpNotFound();

            // Load lại danh sách Coupon và chọn đúng giá trị hiện tại (item.MaPhieuGiamGia)
            ViewBag.Coupons = new SelectList(db.PhieuGiamGia, "Id", "TenPhieu", item.MaPhieuGiamGia);

            return View(item);
        }

        // POST: Sửa quà thưởng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ItemReward model, HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                var itemInDb = db.QuaThuong.Find(model.Id);
                if (itemInDb != null)
                {
                    // 1. Cập nhật thông tin cơ bản
                    itemInDb.TenQua = model.TenQua;
                    itemInDb.DiemYeuCau = model.DiemYeuCau;
                    itemInDb.SoLuong = model.SoLuong;
                    itemInDb.MaPhieuGiamGia = model.MaPhieuGiamGia;

                    // 2. Xử lý ảnh (Chỉ thực hiện nếu có upload ảnh mới)
                    if (imageFile != null && imageFile.ContentLength > 0)
                    {
                        // Xóa ảnh cũ nếu có (trừ ảnh mặc định)
                        if (!string.IsNullOrEmpty(itemInDb.HinhAnh) && itemInDb.HinhAnh != "default_gift.png")
                        {
                            string oldPath = Path.Combine(Server.MapPath("~/Images/Rewards"), itemInDb.HinhAnh);
                            if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                        }

                        // Lưu ảnh mới
                        string ext = Path.GetExtension(imageFile.FileName);
                        string fileName = "Reward_" + System.DateTime.Now.Ticks + ext;
                        string path = Path.Combine(Server.MapPath("~/Images/Rewards"), fileName);

                        imageFile.SaveAs(path);
                        itemInDb.HinhAnh = fileName; // Cập nhật tên ảnh mới vào DB
                    }
                    // Nếu không upload ảnh mới, giữ nguyên itemInDb.HinhAnh cũ

                    db.SaveChanges();
                    TempData["Success"] = "Cập nhật quà thưởng thành công!";
                    return RedirectToAction("Index");
                }
            }

            // Nếu lỗi, load lại dropdown
            ViewBag.Coupons = new SelectList(db.PhieuGiamGia, "Id", "TenPhieu", model.MaPhieuGiamGia);
            return View(model);
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            var item = db.QuaThuong.Find(id);
            if (item != null)
            {
                // Xóa ảnh cũ nếu có (dọn rác server)
                if (!string.IsNullOrEmpty(item.HinhAnh) && item.HinhAnh != "default_gift.png")
                {
                    string path = Path.Combine(Server.MapPath("~/Images/Rewards"), item.HinhAnh);
                    if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                }

                db.QuaThuong.Remove(item);
                db.SaveChanges();
                TempData["Success"] = "Đã xóa quà thưởng.";
            }
            return RedirectToAction("Index");
        }
    }
}