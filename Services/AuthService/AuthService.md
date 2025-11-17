using net_mvc.Helper;

namespace net_mvc.Service;

public class GoogleAuthService
{
    private readonly IConfiguration configuration;
    private GoogleAuthHelper googleAuthHelper;
    public GoogleAuthService(IConfiguration configuration, GoogleAuthHelper googleAuthHelper) { this.configuration = configuration; this.googleAuthHelper = googleAuthHelper; }
    public async Task<object> Login() {
        var url = googleAuthHelper.SetLoginUrl();
        return 1;
    }
}