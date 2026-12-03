using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin.BuilderProperties;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Identity
{
    public class AppUser : IdentityUser
    {
        public string TenNguoiDung { get; set; }
        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}