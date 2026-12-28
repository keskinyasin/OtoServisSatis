using OtoServisSatis.Service.Abstract;
using OtoServisSatis.Service.Concrete;
using OtoServisSatis.Data;
using OtoServisSatis.Entities;
using OtoServisSatis.WebUI.Demo;
using OtoServisSatis.WebUI.Utils;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var demo = builder.Configuration.GetSection("Demo").Get<DemoOptions>() ?? new DemoOptions();
builder.Services.Configure<DemoOptions>(builder.Configuration.GetSection("Demo"));
builder.Services.AddControllersWithViews(options =>
{
    if (demo.Enabled)
    {
        options.Filters.Add<DemoKorumasi>();
    }
});
if (demo.Enabled)
{
    builder.Services.AddHostedService<DemoSifirlamaServisi>();
}
builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddSingleton<IPasswordHasher<Kullanici>, PasswordHasher<Kullanici>>();
builder.Services.AddTransient(typeof(IService<>), typeof(Service<>));
builder.Services.AddTransient<ICarService, CarService>();
builder.Services.AddTransient<IUserService, UserService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(x =>
{
    x.LoginPath = "/Account/Login";
    x.AccessDeniedPath = "/AccessDenied";
    x.LogoutPath = "/Account/Logout";
    x.Cookie.Name = "Tekerya.Oturum";
    // "7 gün girişli kal" seçilmezse oturum 2 saat işlem yapılmayınca biter, seçilirse 7 gün sürer.
    x.ExpireTimeSpan = TimeSpan.FromDays(7);
    x.Cookie.IsEssential = true;
    // Silinen, pasif yapılan ya da rolü değişen kullanıcının açık oturumu geçersiz olur.
    x.Events.OnValidatePrincipal = OturumKontrolu.DogrulaAsync;
});

builder.Services.AddAuthorization(x =>
{
    x.AddPolicy("AdminPolicy", policy => policy.RequireClaim("Role", "Admin"));
    x.AddPolicy("UserPolicy", policy => policy.RequireClaim("Role", "Admin", "User"));
    x.AddPolicy("CustomerPolicy", policy => policy.RequireClaim("Role", "Admin", "User", "Customer"));
});

var app = builder.Build();
OturumKontrolu.Baslat();

using (var scope = app.Services.CreateScope())
{
    if (demo.Enabled)
    {
        // Sunucuda Package Manager Console olmadığı için tablolar açılışta kurulur.
        await scope.ServiceProvider.GetRequiredService<DatabaseContext>().Database.MigrateAsync();
        await DemoVerisi.SifirlaAsync(scope.ServiceProvider, app.Configuration);
    }
    else
    {
        await DbInitializer.InitializeAsync(scope.ServiceProvider, app.Configuration);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

if (demo.Enabled)
{
    // Demo arama sonuçlarında gerçek bir galeri gibi görünmesin.
    app.Use((context, next) =>
    {
        context.Response.Headers["X-Robots-Tag"] = "noindex";
        return next();
    });
}

app.UseStatusCodePagesWithReExecute("/Home/Hata/{0}");
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
            name: "admin",
            pattern: "{area:exists}/{controller=Main}/{action=Index}/{id?}"
          );

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
