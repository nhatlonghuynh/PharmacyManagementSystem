using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    public class AccountController : Controller
    {
        // GET: Admin/Account
        public ActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Create_Emloyee()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create_Emloyee(RegisterVM rvm)
        {
            if (ModelState.IsValid)
            {
                var appDbContext = new AppDbContext();
                var userStore = new AppUserStore(appDbContext);
                var userManager = new AppUserManager(userStore);
                var pwdHash = Crypto.HashPassword(rvm.Password);
                var user = new AppUser()
                {
                    Name = rvm.Name_Customer,
                    Email = rvm.Email,
                    UserName = rvm.Username,
                    PasswordHash = pwdHash,
                    City = rvm.City,
                    Birthday = rvm.DateOfBirth,
                    Address = rvm.Address,
                    PhoneNumber = rvm.PhoneNumber
                };

                IdentityResult identityResult = userManager.Create(user);

                if (identityResult.Succeeded)
                {
                    if (rvm.RoleType == "Manager")
                        userManager.AddToRole(user.Id, "Manager");
                    else if (rvm.RoleType == "Seller")
                        userManager.AddToRole(user.Id, "Seller");

                    return RedirectToAction("Index", "Employees");
                }
            }

            ModelState.AddModelError("New Error", "Invalid Data");
            return View(rvm);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")] 
        public ActionResult Delete(string id)
        {
            using (var db = new AppDbContext())
            {
                var userStore = new AppUserStore(db);
                var userManager = new AppUserManager(userStore);

                var user = userManager.FindById(id);

                if (user == null)
                {
                    TempData["Error"] = "Không tìm thấy nhân viên cần xóa.";
                    return RedirectToAction("Index");
                }

                // Không cho phép xóa admin hoặc customer
                var roles = userManager.GetRoles(user.Id);
                if (roles.Contains("Admin") || roles.Contains("Customer"))
                {
                    TempData["Error"] = "Không thể xóa tài khoản này.";
                    return RedirectToAction("Index");
                }

                IdentityResult result = userManager.Delete(user);

                if (result.Succeeded)
                {
                    TempData["Success"] = "Đã xóa nhân viên thành công.";
                }
                else
                {
                    TempData["Error"] = "Không thể xóa nhân viên.";
                }

                return RedirectToAction("Index", "Employees");
            }
        }
        

        [Authorize(Roles = "Admin")]
        public ActionResult Logout()
        {
            var authenManager = HttpContext.GetOwinContext().Authentication;
            authenManager.SignOut();
            return RedirectToAction("Index", "Home");
        }
    }
}