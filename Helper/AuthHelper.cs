using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using net_mvc.Models;

namespace net_mvc.Helper
{
    public class GoogleToken
    {
        [JsonPropertyName("id_token")]
        public required string Idtoken { get; set; }
        [JsonPropertyName("access_token")]
        public required string AccessToken { get; set; }
        [JsonPropertyName("refresh_token")]
        public string? RefreshToken { get; set; }
    }
    public static class AuthHelper
    {
        public static string SetLoginUrl(string client_id, string redirect_uri)
        {
            return $"https://accounts.google.com/o/oauth2/v2/auth?" +
                $"client_id={client_id}&" +
                $"redirect_uri={redirect_uri}&" +
                "include_granted_scopes=true&" +
                "response_type=code&" +
                "scope=openid%20email"
                ;
        }
        public static async Task<HttpResponseMessage> PostTokenAsync(string code, string client_id, string client_secret, string redirect_uri)
        {
            string url = "https://oauth2.googleapis.com/token";
            return await new HttpClient().PostAsync(url, new FormUrlEncodedContent(
                new Dictionary<string, string>{
                    {"code", code},
                    {"client_id", client_id},
                    {"client_secret", client_secret},
                    {"redirect_uri", redirect_uri},
                    {"grant_type","authorization_code"},
                }
            ));
        }
        public static async Task<JsonWebKeySet?> CacheFactory(ICacheEntry entry)
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(60);
            entry.SlidingExpiration = TimeSpan.FromMinutes(30);
            return await new HttpClient().GetFromJsonAsync<JsonWebKeySet>("https://www.googleapis.com/oauth2/v3/certs");
        }
        public static CookieOptions CookieOptions()
        {
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddMinutes(60),
                IsEssential = true
            };
        }
        static string ExtractKeyId(string jwt)
        {
            return new JwtSecurityTokenHandler().ReadJwtToken(jwt).Header.Kid;
        }
        public static ClaimsPrincipal GetClaimsPrincipal(Author author)
        {
            return new ClaimsPrincipal(new ClaimsIdentity([
                new (ClaimTypes.Email,author.Email),
                new (ClaimTypes.Name,author.Name),
                new (ClaimTypes.MobilePhone,author.Tel),
            ],CookieAuthenticationDefaults.AuthenticationScheme));
        }
    }
}