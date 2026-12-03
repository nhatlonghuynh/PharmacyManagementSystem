using Microsoft.AspNet.Identity;
using QuanLyNhaThuoc.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace QuanLyNhaThuoc.Controllers
{
    public class BaseController : Controller
    {
        // GET: Base
        AppDbContext db = new AppDbContext();
        protected string CurrentUserName()
        {
            if (User.Identity.IsAuthenticated)
            {
                var userId = User.Identity.GetUserId();
                var user = db.Users.Find(userId);
                return user?.Name ?? User.Identity.Name;
            }
            return "";
        }
    }
}