namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class I : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Brands",
                c => new
                    {
                        maNCC = c.Int(nullable: false, identity: true),
                        tenNCC = c.String(),
                        diaChi = c.String(),
                        SDT = c.String(),
                    })
                .PrimaryKey(t => t.maNCC);
            
            CreateTable(
                "dbo.Categories",
                c => new
                    {
                        maLoai = c.Int(nullable: false, identity: true),
                        tenLoai = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.maLoai);
            
            CreateTable(
                "dbo.Products",
                c => new
                    {
                        maSP = c.Int(nullable: false, identity: true),
                        tenSP = c.String(),
                        CachSD = c.String(),
                        donVi = c.String(),
                        donGia = c.Decimal(nullable: false, precision: 18, scale: 2),
                        hanSD = c.DateTime(),
                        congDung = c.String(),
                        thanhPhan = c.String(),
                        maLoai_maLoai = c.Int(),
                        maNCC_maNCC = c.Int(),
                    })
                .PrimaryKey(t => t.maSP)
                .ForeignKey("dbo.Categories", t => t.maLoai_maLoai)
                .ForeignKey("dbo.Brands", t => t.maNCC_maNCC)
                .Index(t => t.maLoai_maLoai)
                .Index(t => t.maNCC_maNCC);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Products", "maNCC_maNCC", "dbo.Brands");
            DropForeignKey("dbo.Products", "maLoai_maLoai", "dbo.Categories");
            DropIndex("dbo.Products", new[] { "maNCC_maNCC" });
            DropIndex("dbo.Products", new[] { "maLoai_maLoai" });
            DropTable("dbo.Products");
            DropTable("dbo.Categories");
            DropTable("dbo.Brands");
        }
    }
}
