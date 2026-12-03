namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddOrdersTables : DbMigration
    {
        public override void Up()
        {
            
            
            
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.OrderDetails", "MaSP", "dbo.Products");
            DropForeignKey("dbo.OrderDetails", "MaHD", "dbo.Orders");
            DropForeignKey("dbo.Orders", "MaKH", "dbo.AspNetUsers");
            DropIndex("dbo.Orders", new[] { "MaKH" });
            DropIndex("dbo.OrderDetails", new[] { "MaSP" });
            DropIndex("dbo.OrderDetails", new[] { "MaHD" });
            DropTable("dbo.Orders");
            DropTable("dbo.OrderDetails");
        }
    }
}
