using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Warehouse_Staff.Controllers
{
    public class AccountController : Controller
    {
        // GET: Warehouse_Staff/Account
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Logout()
        {
            var authenManager = HttpContext.GetOwinContext().Authentication;
            Session.Clear();
            authenManager.SignOut();
            return RedirectToAction("Index", "Home");
        }
    }
}