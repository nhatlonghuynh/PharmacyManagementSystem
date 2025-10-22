using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using QuanLyNhaThuoc.Models;

namespace QuanLyNhaThuoc.Identity
{
    public class AppDbContext :IdentityDbContext<AppUser>
    {
        public AppDbContext() : base("QuanLyNhaThuoc") { }
        public DbSet<Products> Products { get; set; }
        public DbSet<Brands> Brands { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Promotion> Promotion { get; set; }

        public static AppDbContext Create()
        {
            return new AppDbContext();
        }
    }
}