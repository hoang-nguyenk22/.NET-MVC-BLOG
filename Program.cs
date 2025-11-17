using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using net_mvc.Data;
using net_mvc.MiddleWare;
using net_mvc.Services;
using net_mvc.Services.AuthService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = (builder.Configuration["JWT:JWT_COOKIE_NAME"] ?? throw new InvalidOperationException("JWT COOKIE NAME NOT FOUND"))+"1";
        options.LoginPath = "/auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });
// builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");

builder.Services.AddTransient<AuthService>(); // exist during each method call
builder.Services.AddTransient<JwtService>();
builder.Services.AddScoped<BlogService>();
builder.Services.AddMemoryCache();

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("BlogDb")
        ?? throw new InvalidOperationException("Connection String Not Found"))
);

builder.WebHost.ConfigureKestrel(serveroptions =>
{
    serveroptions.ConfigureHttpsDefaults(configureOptions =>
    {
        configureOptions.ServerCertificate = X509CertificateLoader.LoadPkcs12FromFile(
            path: builder.Configuration["CERT_PFX:PATH"] ?? throw new InvalidOperationException("CERT_PFX PATH NOT FOUND"),
            password: builder.Configuration["CERT_PFX:PW"] ?? throw new InvalidOperationException("CERT_PFX PW NOT FOUND")
        );
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseMiddleware<JwtMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
