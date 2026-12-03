using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Warehouse_Staff.Controllers
{
    [Authorize(Roles = "Warehouse_Staff")]
    public class HomeController : Controller
    {
        // GET: Manager/Home
        
        public ActionResult Index()
        {
            return View();
        }
    }
}