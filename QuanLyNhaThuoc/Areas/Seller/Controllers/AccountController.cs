using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Seller.Controllers
{
    public class AccountController : Controller
    {
        // GET: Seller/Account
        [Authorize(Roles = "Seller")]
        public ActionResult Index()
        {
            return View();
        }
        [Authorize(Roles = "Seller")]
        public ActionResult Logout()
        {
            var authenManager = HttpContext.GetOwinContext().Authentication;
            authenManager.SignOut();
            return RedirectToAction("Index", "Home");
        }
    }
}