// using System.IdentityModel.Tokens.Jwt;
// using Microsoft.IdentityModel.Protocols;
// using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace net_mvc.Service
{
    public class GoogleTokenValidator
    {
        private readonly IConfiguration configuration;
        // private readonly IConfigurationManager<OpenIdConnectConfiguration> configurationManager;
        public GoogleTokenValidator(IConfiguration configuration)
        {
            this.configuration = configuration;
            // configurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
            //     "https://accounts.google.com/.well-known/openid-configuration",
            //     new OpenIdConnectConfigurationRetriever()
            // );
        }

    }
}
