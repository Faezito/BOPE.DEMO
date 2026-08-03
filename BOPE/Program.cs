using BOPE;
using BOPE.Libraries.Login;
using BOPE.Libraries.Sessao;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Data.Common;
using System.Globalization;
using Z3.DataAccess.Database;

var builder = WebApplication.CreateBuilder(args);
var culture = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

builder.Services.AddControllersWithViews().AddSessionStateTempDataProvider();

// Autenticação única
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/Home/Login";
    options.AccessDeniedPath = "/Home/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        path: "Logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
    )
    .CreateLogger();

builder.Host.UseSerilog();


builder.Services.AddDbContext<BopeDbContext>(options =>
{
    var strConn = builder.Configuration.GetValue<string>("ConnectionStrings:DB");

    if (string.IsNullOrWhiteSpace(strConn))
    {
        throw new InvalidOperationException(
            "A variável de ambiente para o banco de dados não está definida."
        );
    }

    options.UseSqlServer(strConn);
});

// Data Protection persistente
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(@"C:\keys")) // LOCAL NO SERVIDOR
    .SetApplicationName("BOPE.DEMO");

// Sessão
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpClient();

builder.Services.AddHostedService<ManterAPIOnlineServicos>();

builder.Services.AddScoped<IDapper, DapperDatabase>(x =>
{
    string strProv = "Microsoft.Data.SqlClient";
    string strConn = builder.Configuration.GetValue<string>("ConnectionStrings:DB");

    if (string.IsNullOrWhiteSpace(strConn))
    {
        throw new InvalidOperationException(
            "A variável de ambiente para o banco de dados não está definida."
        );
    }

    DbProviderFactories.RegisterFactory(strProv, Microsoft.Data.SqlClient.SqlClientFactory.Instance);
    return new DapperDatabase(strProv, strConn);
});

builder.Services.Repositorio();
builder.Services.Servicos();

//// Configurações de sessão

builder.Services.AddMemoryCache(); // serve para guardar os dados na memória
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddDistributedMemoryCache();

builder.Services.AddScoped<Sessao>();
builder.Services.AddScoped<LoginUsuario>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseErrorHandling();
app.UseRouting();
app.UseSession();
app.UseCookiePolicy();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Login}/{id?}");

app.Run();