namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updaterewardhistorytable3 : DbMigration
    {
        public override void Up()
        {
            //CreateTable(
            //    "dbo.LichSuDoiThuong",
            //    c => new
            //        {
            //            Id = c.Int(nullable: false, identity: true),
            //            MaQua = c.Int(nullable: false),
            //            MaKH = c.Int(nullable: false),
            //            NgayDoi = c.DateTime(nullable: false),
            //            SoDiemDaDoi = c.Int(nullable: false),
            //        })
            //    .PrimaryKey(t => t.Id)
            //    .ForeignKey("dbo.KhachHang", t => t.MaKH, cascadeDelete: true)
            //    .ForeignKey("dbo.QuaThuong", t => t.MaQua, cascadeDelete: true)
            //    .Index(t => t.MaQua)
            //    .Index(t => t.MaKH);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.LichSuDoiThuong", "MaQua", "dbo.QuaThuong");
            DropForeignKey("dbo.LichSuDoiThuong", "MaKH", "dbo.KhachHang");
            DropIndex("dbo.LichSuDoiThuong", new[] { "MaKH" });
            DropIndex("dbo.LichSuDoiThuong", new[] { "MaQua" });
            DropTable("dbo.LichSuDoiThuong");
        }
    }
}
