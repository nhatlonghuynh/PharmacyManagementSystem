using QuanLyNhaThuoc.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Tokenizer.Symbols;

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