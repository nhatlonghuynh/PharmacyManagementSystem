using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace QuanLyNhaThuoc
{
    public partial class QuanLyNhaThuocDB : DbContext
    {
        public QuanLyNhaThuocDB()
            : base("name=QuanLyNhaThuoc")
        {
        }

        public object Brands { get; internal set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
        }
    }
}
