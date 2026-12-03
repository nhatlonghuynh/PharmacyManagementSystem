namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class C : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Products", "maLoai_maLoai", "dbo.Categories");
            DropForeignKey("dbo.Products", "maNCC_maNCC", "dbo.Brands");
            DropIndex("dbo.Products", new[] { "maLoai_maLoai" });
            DropIndex("dbo.Products", new[] { "maNCC_maNCC" });
            RenameColumn(table: "dbo.Products", name: "maLoai_maLoai", newName: "maLoai");
            RenameColumn(table: "dbo.Products", name: "maNCC_maNCC", newName: "maNCC");
            AlterColumn("dbo.Products", "maLoai", c => c.Int(nullable: false));
            AlterColumn("dbo.Products", "maNCC", c => c.Int(nullable: false));
            CreateIndex("dbo.Products", "maLoai");
            CreateIndex("dbo.Products", "maNCC");
            AddForeignKey("dbo.Products", "maLoai", "dbo.Categories", "maLoai", cascadeDelete: true);
            AddForeignKey("dbo.Products", "maNCC", "dbo.Brands", "maNCC", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Products", "maNCC", "dbo.Brands");
            DropForeignKey("dbo.Products", "maLoai", "dbo.Categories");
            DropIndex("dbo.Products", new[] { "maNCC" });
            DropIndex("dbo.Products", new[] { "maLoai" });
            AlterColumn("dbo.Products", "maNCC", c => c.Int());
            AlterColumn("dbo.Products", "maLoai", c => c.Int());
            RenameColumn(table: "dbo.Products", name: "maNCC", newName: "maNCC_maNCC");
            RenameColumn(table: "dbo.Products", name: "maLoai", newName: "maLoai_maLoai");
            CreateIndex("dbo.Products", "maNCC_maNCC");
            CreateIndex("dbo.Products", "maLoai_maLoai");
            AddForeignKey("dbo.Products", "maNCC_maNCC", "dbo.Brands", "maNCC");
            AddForeignKey("dbo.Products", "maLoai_maLoai", "dbo.Categories", "maLoai");
        }
    }
}
