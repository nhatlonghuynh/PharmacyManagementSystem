using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Warehouse_Staff
{
    public class WarehouseStaffAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Warehouse_Staff";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "Warehouse_Staff_default",
                "Warehouse_Staff/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}