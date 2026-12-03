using Microsoft.Owin;
using Owin;
using System;
using Microsoft.Owin.FileSystems;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security.Cookies;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Web.Http;
using Microsoft.Owin.Security.OAuth;
using QuanLyNhaThuoc.Identity;
using Microsoft.Owin.StaticFiles;

[assembly: OwinStartup(typeof(QuanLyNhaThuoc.Startup))]

namespace QuanLyNhaThuoc
{
    public class Startup
    {
        public static OAuthAuthorizationServerOptions OAuthOptions { get; private set; }

        public void Configuration(IAppBuilder app)
        {
            // 1. Cấu hình Database Context & User Manager
            app.CreatePerOwinContext<AppDbContext>(() => new AppDbContext());
            app.CreatePerOwinContext<AppUserManager>(AppUserManager.Create);

            // 2. Cấu hình File Server (Để App Mobile load được ảnh)
            // Đảm bảo bạn đã tạo thư mục "Images" trong dự án Server và chọn "Copy to Output Directory" hoặc có folder thật
            string rootPath = System.AppDomain.CurrentDomain.BaseDirectory;
            string physicalPath = System.IO.Path.Combine(rootPath, "Images");

            // Kiểm tra folder có tồn tại không để tránh lỗi crash lúc start
            if (!System.IO.Directory.Exists(physicalPath))
            {
                System.IO.Directory.CreateDirectory(physicalPath);
            }

            var fileOptions = new FileServerOptions
            {
                EnableDefaultFiles = false,
                FileSystem = new PhysicalFileSystem(physicalPath),
                RequestPath = new PathString("/Images")
            };
            app.UseFileServer(fileOptions);

            // 3. Cấu hình Cookie (Dành cho Web Admin MVC nếu có dùng chung)
            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
                LoginPath = new PathString("/Account/Login")
            });

            // 4. CẤU HÌNH OAUTH TOKEN (Quan trọng cho App Mobile)
            OAuthOptions = new OAuthAuthorizationServerOptions
            {
                TokenEndpointPath = new PathString("/api/token"),
                Provider = new ApplicationOAuthProvider(),
                AccessTokenExpireTimeSpan = TimeSpan.FromDays(14), // 2 tuần
                AllowInsecureHttp = true
            };

            app.UseOAuthBearerTokens(OAuthOptions);

            // 5. Cấu hình Web API
            var config = new HttpConfiguration();

            // Bật CORS (Cài gói: Install-Package Microsoft.AspNet.WebApi.Cors)
            config.EnableCors(new System.Web.Http.Cors.EnableCorsAttribute("*", "*", "*"));

            config.MapHttpAttributeRoutes();
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            app.UseWebApi(config);

            // 6. Khởi tạo dữ liệu mẫu (Roles & Admin)
            this.CreateRolesAndUsers();
        }

        public void CreateRolesAndUsers()
        {
            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(new AppDbContext()));
            var userManager = new AppUserManager(new AppUserStore(new AppDbContext()));

            // --- TẠO ROLES (Kết hợp đầy đủ các quyền bạn cần) ---

            // 1. Admin
            if (!roleManager.RoleExists("Admin"))
            {
                roleManager.Create(new IdentityRole("Admin"));
            }

            // 2. Manager
            if (!roleManager.RoleExists("Manager"))
            {
                roleManager.Create(new IdentityRole("Manager"));
            }

            // 3. Kho (Lấy từ code 1)
            if (!roleManager.RoleExists("Warehouse_Staff"))
            {
                roleManager.Create(new IdentityRole("Warehouse_Staff"));
            }

            // 4. Bán hàng (Nên thống nhất 1 tên, ở đây tôi giữ Seller_Staff cho giống code 1)
            if (!roleManager.RoleExists("Seller_Staff"))
            {
                roleManager.Create(new IdentityRole("Seller_Staff"));
            }

            // 5. Khách hàng
            if (!roleManager.RoleExists("Customer"))
            {
                roleManager.Create(new IdentityRole("Customer"));
            }

            // --- TẠO USER ADMIN MẶC ĐỊNH ---
            if (userManager.FindByName("admin") == null)
            {
                var user = new AppUser();
                user.UserName = "admin";
                user.Email = "admin@gmail.com";

                // Mật khẩu bắt buộc phải đủ mạnh (Có chữ hoa, thường, số, ký tự đặc biệt) tuỳ config
                // Nếu config đơn giản thì "admin123" ok.
                var chkUser = userManager.Create(user, "Admin@123");

                if (chkUser.Succeeded)
                {
                    userManager.AddToRole(user.Id, "Admin");
                }
            }
        }
    }
}