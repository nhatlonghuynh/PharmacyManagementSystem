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
        public DateTime? Birthday { get; set; }
        public string Address {get; set;}
        public string City {get; set;}
        public string Name { get; internal set; }
        public string Gender { get; set; }
        [InverseProperty("User")]
        public virtual RedemptionPoints Points { get; set; }
        [InverseProperty("User")]
        public virtual ICollection<RedemptionPointsManager> LichSuDoiThuong { get; set; }
        [InverseProperty("User")]
        public virtual ICollection<CouponManager> PhieuGiamGiaDaNhan { get; set; }
        [InverseProperty("User")]
        public virtual ICollection<Prescription> ToaThuoc { get; set; }

    }
}