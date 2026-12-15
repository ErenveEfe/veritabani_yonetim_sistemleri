using System.Diagnostics;
using System.Net.Sockets;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using UniVerse.Web.Data;
using UniVerse.Web.Services;

const string defaultUrl = "http://localhost:5180";
var noBrowser = args.Contains("--no-browser", StringComparer.OrdinalIgnoreCase)
    || string.Equals(Environment.GetEnvironmentVariable("UNIVERSE_NO_BROWSER"), "1", StringComparison.OrdinalIgnoreCase);

// Published .exe baska bir calisma dizininden (kisayol vb.) acilsa bile wwwroot ve appsettings.json'i bulsun
var contentRoot = Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"))
    ? Directory.GetCurrentDirectory()
    : AppContext.BaseDirectory;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = contentRoot
});

var configuredUrls = builder.Configuration[WebHostDefaults.ServerUrlsKey];
if (string.IsNullOrWhiteSpace(configuredUrls))
{
    builder.WebHost.UseUrls(defaultUrl);
}

var targetUrl = (configuredUrls ?? defaultUrl).Split(';', StringSplitOptions.RemoveEmptyEntries)[0].Trim();

// Uygulama bu portta zaten calisiyorsa hata vermek yerine tarayiciyi acip temiz cik
if (Uri.TryCreate(targetUrl, UriKind.Absolute, out var parsedUri) && IsPortOpen(parsedUri.Host, parsedUri.Port))
{
    Console.WriteLine($"UniVerse zaten calisiyor: {targetUrl}");
    if (!noBrowser)
    {
        TryOpenBrowser(targetUrl);
    }
    return;
}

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

app.Lifetime.ApplicationStarted.Register(() =>
{
    var addresses = app.Services.GetRequiredService<IServer>()
        .Features.Get<IServerAddressesFeature>()?.Addresses;
    var launchUrl = addresses?.FirstOrDefault() ?? targetUrl;

    Console.WriteLine("==================================================");
    Console.WriteLine($" UniVerse hazir: {launchUrl}");
    Console.WriteLine(" Durdurmak icin pencereyi kapatin veya Ctrl+C.");
    Console.WriteLine("==================================================");

    if (!noBrowser)
    {
        TryOpenBrowser(launchUrl);
    }
});

app.Run();

static bool IsPortOpen(string host, int port)
{
    try
    {
        using var client = new TcpClient();
        var connectTask = client.ConnectAsync(host == "localhost" ? "127.0.0.1" : host, port);
        return connectTask.Wait(TimeSpan.FromMilliseconds(250)) && client.Connected;
    }
    catch
    {
        return false;
    }
}

static void TryOpenBrowser(string url)
{
    try
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = url,
            UseShellExecute = true
        });
    }
    catch
    {
        // Tarayici otomatik acilamazsa kullanici konsoldaki linkten acabilir
    }
}
