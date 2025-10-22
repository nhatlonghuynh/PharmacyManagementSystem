using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Seller.Controllers
{
    public class HomeController : Controller
    {
        // GET: Seller/Home
        [Authorize(Roles = "Seller")]
        public ActionResult Index()
        {
            return View();
        }
    }
}