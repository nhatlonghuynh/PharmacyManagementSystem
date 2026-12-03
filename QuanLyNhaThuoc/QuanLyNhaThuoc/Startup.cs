using Microsoft.Owin;
using Owin;
using System;
using System.Threading.Tasks;

using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security.Cookies;
using Microsoft.AspNet.Identity.EntityFramework;

using System.Web.Http;
using Microsoft.Owin.Security.OAuth;

using QuanLyNhaThuoc.Identity;

[assembly: OwinStartup(typeof(QuanLyNhaThuoc.Startup))]

namespace QuanLyNhaThuoc
{
    public class Startup
    {
        public static OAuthAuthorizationServerOptions OAuthOptions { get; private set; } //Bổ sung sau
        public void Configuration(IAppBuilder app)
        {
            app.UseCookieAuthentication(new CookieAuthenticationOptions()
            {
                AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
                LoginPath = new PathString("/Account/Login")
            });

            app.CreatePerOwinContext<AppDbContext>(() => new AppDbContext());
            app.CreatePerOwinContext<AppUserManager>(AppUserManager.Create);

            this.CreateRolesAndUsers();
            //---------- Bổ sung sau 
            var config = new HttpConfiguration();

            // Đăng ký API Route (trong trường hợp bạn chưa có WebApiConfig.cs riêng)
            config.MapHttpAttributeRoutes();
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            OAuthOptions = new OAuthAuthorizationServerOptions
            {
                TokenEndpointPath = new PathString("/api/token"), // Endpoint đăng nhập (Mobile sẽ POST tới đây)
                Provider = new ApplicationOAuthProvider(),       // Lớp xử lý xác thực
                AccessTokenExpireTimeSpan = TimeSpan.FromDays(1), // Thời gian sống của token

                // Cần thiết cho môi trường DEV (nên là false khi deploy HTTPS)
                AllowInsecureHttp = true
            };

            app.UseOAuthBearerTokens(OAuthOptions);
            app.UseOAuthBearerAuthentication(new OAuthBearerAuthenticationOptions());


            // --- BƯỚC 4: Cấu hình Cookie (Giữ nguyên) ---
            app.UseCookieAuthentication(new CookieAuthenticationOptions()
            {
                AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
                LoginPath = new PathString("/Account/Login")
            });

            // Sử dụng Web API
            app.UseWebApi(config);

            this.CreateRolesAndUsers();
        }

        public void CreateRolesAndUsers()
        {
            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(new AppDbContext()));
            var appDbContext = new AppDbContext();
            var appUserStore = new AppUserStore(appDbContext);
            var userManager = new AppUserManager(appUserStore);

            if (!roleManager.RoleExists("Admin"))
            {
                var role = new IdentityRole();
                role.Name = "Admin";
                roleManager.Create(role);
            }

            if (userManager.FindByName("admin") == null)
            {
                var user = new AppUser();
                user.UserName = "admin";
                user.Email = "admin@gmail.com";
                string usePwd = "admin123";

                var chkUser = userManager.Create(user, usePwd);
                if (chkUser.Succeeded)
                {
                    userManager.AddToRole(user.Id, "Admin");
                }
            }

            if (!roleManager.RoleExists("Manager"))
            {
                var role = new IdentityRole();
                role.Name = "Manager";
                roleManager.Create(role);
            }

            if (!roleManager.RoleExists("Seller"))
            {
                var role = new IdentityRole();
                role.Name = "Seller";
                roleManager.Create(role);
            }

            if (!roleManager.RoleExists("Customer"))
            {
                var role = new IdentityRole();
                role.Name = "Customer";
                roleManager.Create(role);
            }
        }
    }
}
