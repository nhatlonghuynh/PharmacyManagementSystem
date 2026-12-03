using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using QuanLyNhaThuoc.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq; // Để dùng Include
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Controllers
{
    // Kế thừa BaseController để hiển thị "Xin chào..."
    public class ProfileController : BaseController
    {
        private readonly UserManager<AppUser> _userManager;

        public ProfileController()
        {
            var userStore = new UserStore<AppUser>(new AppDbContext());
            _userManager = new UserManager<AppUser>(userStore);
        }

        // GET: Profile/Index (Xem thông tin)
        public ActionResult Index()
        {
            var userId = User.Identity.GetUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var model = new UserViewModel();

            // 1. Kiểm tra xem có phải Nhân Viên không?
            var employee = db.NhanVien.Include(e => e.Account).FirstOrDefault(e => e.AccountId == userId);
            if (employee != null)
            {
                model.Id = userId;
                model.Name = employee.HoTen;
                model.Address = employee.DiaChi;
                model.BirthDay = employee.NgaySinh;
                model.PhoneNumber = employee.SDT;
                model.Email = employee.Account.Email; // Email lấy từ Identity
                model.UserName = employee.Account.UserName;
                // model.City = ... (Nếu bảng NV ko có City thì để trống hoặc cắt từ địa chỉ)

                // Lấy Role
                model.Roles = _userManager.GetRoles(userId).ToList();
                return View(model);
            }

            // 2. Kiểm tra xem có phải Khách Hàng không?
            var customer = db.KhachHang.Include(c => c.Account).FirstOrDefault(c => c.AccountId == userId);
            if (customer != null)
            {
                model.Id = userId;
                model.Name = customer.HoTen;
                model.Address = customer.DiaChi;
                model.BirthDay = customer.NgaySinh;
                model.PhoneNumber = customer.SoDienThoai;
                model.Gender = customer.GioiTinh;
                model.Email = customer.Account.Email;
                model.UserName = customer.Account.UserName;

                model.Roles = _userManager.GetRoles(userId).ToList();
                return View(model);
            }

            // 3. Trường hợp Admin hệ thống (Không có hồ sơ NV/KH)
            var user = _userManager.FindById(userId);
            if (user != null)
            {
                model.Id = user.Id;
                model.Name = "Quản trị viên";
                model.Email = user.Email;
                model.UserName = user.UserName;
                model.Roles = _userManager.GetRoles(userId).ToList();
                return View(model);
            }

            return HttpNotFound();
        }

        // GET: Profile/Edit (Mở form sửa)
        [HttpGet]
        public ActionResult Edit()
        {
            var userId = User.Identity.GetUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var model = new UserViewModel { Id = userId };

            // Tìm dữ liệu cũ để điền vào form
            var employee = db.NhanVien.FirstOrDefault(e => e.AccountId == userId);
            if (employee != null)
            {
                model.Name = employee.HoTen;
                model.Address = employee.DiaChi;
                model.BirthDay = employee.NgaySinh;
                model.PhoneNumber = employee.SDT;
                return View(model);
            }

            var customer = db.KhachHang.FirstOrDefault(c => c.AccountId == userId);
            if (customer != null)
            {
                model.Name = customer.HoTen;
                model.Address = customer.DiaChi;
                model.BirthDay = customer.NgaySinh;
                model.PhoneNumber = customer.SoDienThoai;
                model.Gender = customer.GioiTinh;
                return View(model);
            }

            // Admin thuần túy thì không có gì để sửa profile cá nhân (ngoài pass)
            TempData["Error"] = "Tài khoản quản trị không có hồ sơ chi tiết để chỉnh sửa.";
            return RedirectToAction("Index");
        }

        // POST: Profile/Edit (Lưu sửa đổi)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UserViewModel model)
        {
            // Bỏ qua validate các trường không cần thiết nếu có
            if (!ModelState.IsValid) return View(model);

            var userId = User.Identity.GetUserId();

            // 1. Cập nhật cho Nhân Viên
            var employee = db.NhanVien.FirstOrDefault(e => e.AccountId == userId);
            if (employee != null)
            {
                employee.HoTen = model.Name;
                employee.DiaChi = model.Address;
                employee.NgaySinh = model.BirthDay.Value;
                employee.SDT = model.PhoneNumber;
                // employee.CCCD = ... (Nếu cho sửa)

                db.SaveChanges();

                // Cập nhật lại Session tên hiển thị ngay lập tức
                Session["UserFullName"] = employee.HoTen;

                TempData["SuccessMessage"] = "Cập nhật hồ sơ nhân viên thành công!";
                return RedirectToAction("Index");
            }

            // 2. Cập nhật cho Khách Hàng
            var customer = db.KhachHang.FirstOrDefault(c => c.AccountId == userId);
            if (customer != null)
            {
                customer.HoTen = model.Name;
                customer.DiaChi = model.Address;
                customer.NgaySinh = model.BirthDay;
                customer.SoDienThoai = model.PhoneNumber;
                customer.GioiTinh = model.Gender;

                db.SaveChanges();

                // Cập nhật lại Session tên hiển thị
                Session["UserFullName"] = customer.HoTen;

                TempData["SuccessMessage"] = "Cập nhật hồ sơ khách hàng thành công!";
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }

        // GET: ChangePassword (Đổi mật khẩu - Giữ nguyên logic Identity)
        [HttpGet]
        public ActionResult ChangePassword()
        {
            var model = new ChangePasswordViewModel
            {
                Id = User.Identity.GetUserId(),
                IsAdminChange = false
            };
            return View(model);
        }

        // POST: ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = User.Identity.GetUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var result = _userManager.ChangePassword(userId, model.OldPassword, model.NewPassword);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
                return RedirectToAction("Index");
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error);
                }
            }
            return View(model);
        }
    }
}