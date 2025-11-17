using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
// using System.Text;
// using System.Text.Json;
// using System.Text.Json.Serialization;
// using System.Threading.Tasks;

// using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
// using Microsoft.IdentityModel.Protocols.Configuration;
using Microsoft.IdentityModel.Tokens;
using net_mvc.Helper;
using net_mvc.Models;

namespace net_mvc.Services.AuthService
{
    public class AuthService(IConfiguration configuration, IMemoryCache cache)
    {
        private readonly IConfiguration configuration = configuration;
        private readonly IMemoryCache cache = cache;
        public string STATE_COOKIE_NAME => configuration["STATE_COOKIE_NAME"]
        ?? throw new InvalidOperationException("STATE COOKIE NAME NOT FOUND");
        private string GOOGLE_CLIENT_ID => configuration["GOOGLE_AUTH:GOOGLE_OAUTH_CLIENT_ID"]
        ?? throw new InvalidOperationException("GOOGLE CLIENT ID NOT FOUND");
        private string GOOGLE_REDIRECT_URI => configuration["GOOGLE_AUTH:GOOGLE_REDIRECT_URI"]
        ?? throw new InvalidOperationException("GOOGLE REDIRECT URI NOT FOUND");
        private string GOOGLE_CLIENT_SECRET => configuration["GOOGLE_AUTH:GOOGLE_OAUTH_CLIENT_SECRET"]
        ?? throw new InvalidOperationException("GOOGLE CLIENT SECRET NOT FOUND");
        public string SetLoginUrl()
        {
            return AuthHelper.SetLoginUrl(
                client_id: GOOGLE_CLIENT_ID,
                redirect_uri: GOOGLE_REDIRECT_URI
            );
        }
        public async Task<HttpResponseMessage> PostTokenAsync(string code)
        {
            return await AuthHelper.PostTokenAsync(code: code,
                client_id: GOOGLE_CLIENT_ID,
                client_secret: GOOGLE_CLIENT_SECRET,
                redirect_uri: GOOGLE_REDIRECT_URI
            );
        }
        public async Task<ClaimsPrincipal> GetClaimsPrincipalAsync(string id_token) // only id token is jwt
        {
            var jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
            var key = await GetSecurityKey(keyid: jwtSecurityTokenHandler.ReadJwtToken(id_token).Header.Kid);
            return jwtSecurityTokenHandler.ValidateToken(id_token, new TokenValidationParameters
            {
                ValidIssuers = ["https://accounts.google.com", "accounts.google.com"],
                ValidAudience = GOOGLE_CLIENT_ID,
                IssuerSigningKey = key,
                ClockSkew = TimeSpan.FromMinutes(1)
                // IssuerSigningKeyResolver = (token, securityToken, kid, validationParams) => new List<SecurityKey> { key }
            }, out _);
        }
        async Task<JsonWebKeySet> GetCacheGooglePublicKeys()
        {
            return await cache.GetOrCreateAsync("GOOGLE_SIGNING_KEYS", async entry => await AuthHelper.CacheFactory(entry)); // doc seem to have handled race condition
        }
        async Task<RsaSecurityKey> GetSecurityKey(string keyid) // kid
        {
            var keysAsync = await GetCacheGooglePublicKeys();
            var key = keysAsync.Keys.First(k => k.KeyId == keyid);
            var rSA = RSA.Create();
            rSA.ImportParameters(new RSAParameters
            {
                Modulus = Base64UrlEncoder.DecodeBytes(key.N),
                Exponent = Base64UrlEncoder.DecodeBytes(key.E),
            });
            return new RsaSecurityKey(rSA);
        }
        public CookieOptions CookieOptions() { return AuthHelper.CookieOptions(); }

        public string GenerateJwtToken(IEnumerable<Claim> claims) { return new JwtService(configuration).GenerateJwtToken(claims); }
        public string GetJwtCookieName() { return new JwtService(configuration).JWT_COOKIE_NAME; }
        public ClaimsPrincipal GetClaimsPrincipal(Author author) { return AuthHelper.GetClaimsPrincipal(author); }
    }
}