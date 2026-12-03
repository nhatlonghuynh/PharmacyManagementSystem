namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update212 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DiaChi",
                c => new
                    {
                        MaDC = c.Int(nullable: false, identity: true),
                        MaKH = c.Int(nullable: false),
                        Tinh = c.String(),
                        Huyen = c.String(),
                        Xa = c.String(),
                        Duong = c.String(),
                        MacDinh = c.Boolean(nullable: false),
                        NgayTao = c.DateTime(nullable: false),
                        NgayCapNhat = c.DateTime(),
                    })
                .PrimaryKey(t => t.MaDC)
                .ForeignKey("dbo.KhachHang", t => t.MaKH, cascadeDelete: true)
                .Index(t => t.MaKH);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DiaChi", "MaKH", "dbo.KhachHang");
            DropIndex("dbo.DiaChi", new[] { "MaKH" });
            DropTable("dbo.DiaChi");
        }
    }
}
