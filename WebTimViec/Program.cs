using Microsoft.EntityFrameworkCore;
using WebTimViec.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using WebTimViec.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDataProtection();
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Smtp"));
builder.Services.Configure<PasswordResetOptions>(builder.Configuration.GetSection("PasswordReset"));
builder.Services.AddSingleton<PasswordResetService>();
builder.Services.AddSingleton<PasswordResetEmailService>();
builder.Services.AddSingleton<IPasswordResetEmailQueue>(services =>
    services.GetRequiredService<PasswordResetEmailService>());
builder.Services.AddHostedService(services => services.GetRequiredService<PasswordResetEmailService>());
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (rejected, cancellationToken) =>
    {
        rejected.HttpContext.Response.Headers.RetryAfter = "900";
        rejected.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await rejected.HttpContext.Response.WriteAsync(
            "Bạn đã gửi quá nhiều yêu cầu. Vui lòng thử lại sau 15 phút.", cancellationToken);
    };

    foreach (var (name, limit) in new[] { ("ForgotPassword", 5), ("ResetPassword", 10) })
    {
        options.AddPolicy(name, httpContext => RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = limit,
                Window = TimeSpan.FromMinutes(15),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
    }
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Events.OnValidatePrincipal = async cookieContext =>
        {
            var db = cookieContext.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            var user = int.TryParse(cookieContext.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out int userId)
                ? await db.NguoiDungs.AsNoTracking()
                    .Where(user => user.MaNguoiDung == userId && user.TrangThai)
                    .Select(user => new { user.MatKhau })
                    .SingleOrDefaultAsync(cookieContext.HttpContext.RequestAborted)
                : null;
            bool active = user is not null && PasswordService.MatchesSecurityStamp(
                cookieContext.Principal?.FindFirstValue(PasswordService.SecurityStampClaim), user.MatKhau);
            if (!active)
            {
                cookieContext.RejectPrincipal();
                await cookieContext.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
