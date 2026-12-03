using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    public class EmployeesController : Controller
    {
        // GET: Admin/Employees
        public ActionResult Index()
        {
            return View();
        }
    }
}