using System.Security.Claims;
using net_mvc.Services.AuthService;

namespace net_mvc.MiddleWare
{
    public class JwtMiddleware(RequestDelegate next, JwtService jwtService)
    {
        private readonly RequestDelegate next = next;
        private readonly JwtService jwtService = jwtService;
        public async Task Invoke(HttpContext httpContext)
        {
            Console.WriteLine($"REQUEST PATH: {httpContext.Request.Path}");
            var paths = jwtService._PATHS;
            try
            {
                paths.ForEach(p =>
                {
                    if (httpContext.Request.Path.StartsWithSegments(p, out _, out _))
                    {
                        var jwtSecurityToken = jwtService.ValidateJwtSecurityToken(
                            httpContext.Request.Cookies[jwtService.JWT_COOKIE_NAME]);
                        httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(jwtSecurityToken.Claims));
                    }
                    return; // exit for loop to await next
                });
            }
            catch
            {
                httpContext.Response.Cookies.Delete(jwtService.JWT_COOKIE_NAME);
                httpContext.Response.Redirect("/auth");
                return;
            }
            await next(context: httpContext);
        }
    }
}