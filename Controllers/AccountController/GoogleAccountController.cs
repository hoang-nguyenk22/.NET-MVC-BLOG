// using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

// using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
// using net_mvc.Data;
using net_mvc.Helper;
// using net_mvc.Models;
using net_mvc.Services;
using net_mvc.Services.AuthService;
// using Npgsql;
// using net_mvc.Service;

namespace net_mvc.Controllers.AccountController;

[Route("auth/google")]
public class GoogleAccountController(AuthService googleAuthService, BlogService blogService) : Controller
{
    private readonly AuthService googleAuthService = googleAuthService;
    private readonly BlogService blogService = blogService;

    [Route("login")]
    public async Task<IActionResult> Login_GoogleRedirectAsync()
    {
        string state = Guid.NewGuid().ToString("N");
        HttpContext.Response.Cookies.Append(googleAuthService.STATE_COOKIE_NAME,state,googleAuthService.CookieOptions());
        string google_login_url = $"{googleAuthService.SetLoginUrl()}&state={state}";
        return Redirect(google_login_url);
    }
    [Route("callback")]
    public async Task<IActionResult> GoogleCallBackAsync(string code, string state)
    {
        if (state != HttpContext.Request.Cookies[googleAuthService.STATE_COOKIE_NAME]) return BadRequest("Unexpected State Error. Wait A Few Moment Or Try Again");
        Response.Cookies.Delete(googleAuthService.STATE_COOKIE_NAME);
        
        var response = await googleAuthService.PostTokenAsync(code);
        if (!response.IsSuccessStatusCode) return BadRequest("Authentication Response Failed. Wait For A Few Moment Or Try Again.");

        var googleToken = await response.Content.ReadFromJsonAsync<GoogleToken>();
        var claimsPrincipal = await googleAuthService.GetClaimsPrincipalAsync(googleToken.Idtoken);
        
        string Name = claimsPrincipal.Identity?.Name,
            Email = claimsPrincipal.FindFirstValue(ClaimTypes.Email),
            Tel = claimsPrincipal.FindFirst(ClaimTypes.MobilePhone)?.Value;
        if (Email is null) return BadRequest("Unexpected Error. Wait A Few Moment Or Try Again");

        var author = await blogService.GetCreateAuthorAsync(email: Email, name: Name, tel: Tel);

        var jwt_value = googleAuthService.GenerateJwtToken(claimsPrincipal.Claims);
        Response.Cookies.Append(googleAuthService.GetJwtCookieName(),
            value: jwt_value,
            options: googleAuthService.CookieOptions()
        );
        
        await HttpContext.SignInAsync(
            principal: googleAuthService.GetClaimsPrincipal(author),
            scheme: CookieAuthenticationDefaults.AuthenticationScheme,
            properties: new AuthenticationProperties
            {
                IsPersistent = true,
                AllowRefresh = true,
                IssuedUtc = DateTimeOffset.UtcNow,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60)
            }
        );
        return Redirect("/");
    }
    [Route("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(scheme: CookieAuthenticationDefaults.AuthenticationScheme);
        Response.Cookies.Delete(googleAuthService.GetJwtCookieName());
        return Redirect("https://accounts.google.com/Logout");
    }
}