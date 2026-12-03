namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RecreateDiemThuong : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DiemThuong",
                c => new
                {
                    MaKH = c.String(nullable: false, maxLength: 128),
                    Diem = c.Int(nullable: false),
                    TongDiemTichLuy = c.Int(nullable: false),
                    CapDoKhachHang = c.String(),
                })
                .PrimaryKey(t => t.MaKH)
                .ForeignKey("dbo.AspNetUsers", t => t.MaKH)
                .Index(t => t.MaKH);
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.DiemThuong", name: "IX_MaKH", newName: "IX_User_Id");
            RenameColumn(table: "dbo.DiemThuong", name: "MaKH", newName: "User_Id");
            AddColumn("dbo.DiemThuong", "MaKH", c => c.String(nullable: false, maxLength: 128));
        }
    }
}
