using TECHNOSYNCERP.Middleware;
using TECHNOSYNCERP.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication("AppAuth")
    .AddCookie("AppAuth", options =>
    {
        options.Cookie.Name = "AppAuthCookie";   // 🔥 important
        options.LoginPath = "/Home/Index";
        options.AccessDeniedPath = "/Home/Index";

        options.ExpireTimeSpan = TimeSpan.FromDays(1);
        options.SlidingExpiration = false;

        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });
// 🔥 Authorization (THIS WAS MISSING)
builder.Services.AddAuthorization();

// Cache & Services
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<TransactionNotification>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 🔥 ORDER MATTERS
app.UseAuthentication();
app.UseMiddleware<CookieValidationMiddleware>();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
