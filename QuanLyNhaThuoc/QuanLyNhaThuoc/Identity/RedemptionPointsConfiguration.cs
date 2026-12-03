using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity.ModelConfiguration;
using QuanLyNhaThuoc.Models;

namespace QuanLyNhaThuoc.Identity
{
    public class RedemptionPointsConfiguration : EntityTypeConfiguration<RedemptionPoints>
    {
        public RedemptionPointsConfiguration()
        {
            this.HasKey(p => p.MaKH);

            // 2. Cấu hình quan hệ 1-1 (Optional)
            // Nghĩa là: RedemptionPoints YÊU CẦU User, nhưng User TÙY CHỌN có Points.
            // EF6 sẽ tự hiểu MaKH là FK trỏ về AppUser.Id
            this.HasRequired(p => p.User)
                .WithOptional(u => u.Points);
        }
    }
}