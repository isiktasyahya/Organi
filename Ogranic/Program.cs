using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Ogranic.Context;
using Ogranic.CQRSPattern.Handlers;
using Ogranic.DataAccess;
using Ogranic.DataAccess.ObserverDessignPattern;
using Ogranic.UnitOfWorkPattern;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<OgranicContext>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// builder kısmına (servisler)
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

// ---- IDENTITY ----
builder.Services.AddIdentity<AppUser, AppRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 3;
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false;
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedPhoneNumber = false;
})
.AddEntityFrameworkStores<OgranicContext>();

builder.Services.AddScoped<GetProductQueryHandler>();
builder.Services.AddScoped<GetCategoryQueryHandler>();
builder.Services.AddScoped<GetProductWithTrandingQueryHandler>();

// Giriş yapılmamışsa buraya yönlendir
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Login/Index";
    options.AccessDeniedPath = "/Login/Index";
});

builder.Services.AddScoped(typeof(IGenericDal<>), typeof(GenericRepository<>));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Default}/{action=Index}/{id?}");   // ← Login yerine Default

app.Run();