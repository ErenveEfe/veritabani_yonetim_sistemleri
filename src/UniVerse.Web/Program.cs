using Microsoft.AspNetCore.Authentication.Cookies;
using UniVerse.Web.Data;
using UniVerse.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Veri Erişim ve İş Servisleri (Katmanlı Mimari DI Kayıtları)
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<LookupRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<QuestionRepository>();
builder.Services.AddScoped<ModerationRepository>();
builder.Services.AddSingleton<PasswordPolicyService>();

// Cookie Tabanlı Kimlik Doğrulama ve 3 Rol (STUDENT, MODERATOR, ADMIN) Yetkilendirmesi
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "UniVerse.Auth";
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
