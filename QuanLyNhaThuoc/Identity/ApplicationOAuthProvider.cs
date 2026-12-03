using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using System.Security.Claims;
using System.Threading.Tasks;
using Owin;

namespace QuanLyNhaThuoc.Identity
{
    public class ApplicationOAuthProvider : OAuthAuthorizationServerProvider
    {
        // --- Hàm xử lý ĐĂNG NHẬP (Nhận username/password) ---
        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            // Cho phép truy cập từ mọi nơi (CORS)
            context.OwinContext.Response.Headers.Add("Access-Control-Allow-Origin", new[] { "*" });

            // Lấy User Manager từ OWIN Context
            var userManager = context.OwinContext.GetUserManager<AppUserManager>();

            // 1. Tìm kiếm và xác thực người dùng
            var user = await userManager.FindAsync(context.UserName, context.Password);

            if (user == null)
            {
                context.SetError("invalid_grant", "Tên đăng nhập hoặc mật khẩu không chính xác.");
                return;
            }

            // 2. Tạo Claims Identity (thông tin chứa trong token)
            ClaimsIdentity oAuthIdentity = await userManager.CreateIdentityAsync(user,
               OAuthDefaults.AuthenticationType);

            // Lấy danh sách Role và thêm vào token (Claims)
            var roles = await userManager.GetRolesAsync(user.Id);
            foreach (var role in roles)
            {
                oAuthIdentity.AddClaim(new Claim(ClaimTypes.Role, role));
            }

            // 3. Tạo Authentication Ticket và Token
            var ticket = new AuthenticationTicket(oAuthIdentity, new AuthenticationProperties());
            context.Validated(ticket);
        }

        // Hàm này cho phép client kết nối mà không cần client_secret (phù hợp với mobile/SPA)
        public override Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            context.Validated();
            return Task.FromResult<object>(null);
        }
    }
}