using QuanLyNhaThuoc.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("LichSuDoiThuong")]
    public class RedemptionPointsManager
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("User")]
        public string UserId { get; set; }
        [ForeignKey("Reward")]
        public int MaQua { get; set; }
        public DateTime NgayDoi { get; set; }
        public int DiemSuDung { get; set; }
        public virtual AppUser User { get; set; }
        public virtual ItemReward Reward { get; set; }
    }
}