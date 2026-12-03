using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace QuanLyNhaThuoc.Models
{
    [Table("LichSuDoiThuong")]
    public class RewardHistory
    {
        [Key]
        public int Id { get; set; }
        public int MaQua { get; set; }
        public int MaKH { get; set; }
        public DateTime NgayDoi { get; set; } = DateTime.Now;
        public int SoDiemDaDoi { get; set; }
        [ForeignKey("MaQua")]
        public virtual ItemReward ItemReward { get; set; }
        [ForeignKey("MaKH")]
        public virtual Customer Customer { get; set; }
    }
}