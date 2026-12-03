using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Controllers
{
    public class ProfileController : Controller
    {
        // GET: Profile
        public ActionResult Index()
        {
            using (var db = new AppDbContext())
            {
                // Lấy Id người dùng hiện tại
                var currentUserId = User.Identity.GetUserId();

                if (currentUserId == null)
                    return RedirectToAction("Login", "Account"); // chưa login

                // Lấy user từ DB
                var user = db.Users
                    .Where(u => u.Id == currentUserId)
                    .FirstOrDefault();

                if (user == null)
                    return HttpNotFound();

                // Map sang ViewModel
                var model = new UserViewModel
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Address = user.Address,
                    City = user.City,
                    BirthDay = user.Birthday,
                    PhoneNumber = user.PhoneNumber,
                    Gender = user.Gender,
                    Roles = user.Roles
                                .Join(db.Roles,
                                      ur => ur.RoleId,
                                      r => r.Id,
                                      (ur, r) => r.Name)
                                .Distinct()
                                .ToList()
                };

                return View(model);
            }
        }

        [HttpGet]
        public ActionResult Edit()
        {
            using (var db = new AppDbContext())
            {
                var currentUserId = User.Identity.GetUserId();

                if (currentUserId == null)
                    return RedirectToAction("Login", "Account");

                var user = db.Users.Find(currentUserId);
                if (user == null)
                    return HttpNotFound();

                var model = new UserViewModel
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Address = user.Address,
                    City = user.City,
                    BirthDay = user.Birthday,
                    PhoneNumber = user.PhoneNumber,
                    Gender = user.Gender
                };

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UserViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (var db = new AppDbContext())
            {
                var user = db.Users.Find(model.Id);
                if (user == null)
                    return HttpNotFound();

                // Cập nhật các thông tin cho phép chỉnh sửa
                user.Name = model.Name;
                user.Email = model.Email;
                user.Address = model.Address;
                user.City = model.City;
                user.Birthday = model.BirthDay;
                user.PhoneNumber = model.PhoneNumber;
                user.Gender = model.Gender;

                db.SaveChanges();
            }

            TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("Index");
        }

        private readonly UserManager<AppUser> _userManager;

        public ProfileController()
        {
            var userStore = new UserStore<AppUser>(new AppDbContext());
            _userManager = new UserManager<AppUser>(userStore);
        }

        // GET: Profile/ChangePassword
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

        // POST: Profile/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = User.Identity.GetUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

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