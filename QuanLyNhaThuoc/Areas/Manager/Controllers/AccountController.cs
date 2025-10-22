using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Manager.Controllers
{
    public class AccountController : Controller
    {
        // GET: Manager/Account
        [Authorize(Roles = "Manager")]
        public ActionResult Index()
        {
            return View();
        }
        [Authorize(Roles = "Manager")]
        public ActionResult Logout()
        {
            var authenManager = HttpContext.GetOwinContext().Authentication;
            authenManager.SignOut();
            return RedirectToAction("Index", "Home");
        }
    }
}