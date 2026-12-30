using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using WebTimViec.Data;

namespace WebTimViec.Services;

public sealed class SmtpOptions
{
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public string FromName { get; set; } = "ProfileViet";
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public sealed class PasswordResetOptions
{
    public string PublicBaseUrl { get; set; } = "http://localhost:5262";
}

public interface IPasswordResetEmailQueue
{
    bool IsConfigured { get; }
    bool TryQueue(string email);
}

public class PasswordResetEmailService(
    IServiceScopeFactory scopeFactory,
    PasswordResetService resetService,
    IOptions<SmtpOptions> smtpOptions,
    IOptions<PasswordResetOptions> resetOptions,
    IHostEnvironment environment,
    ILogger<PasswordResetEmailService> logger) : BackgroundService, IPasswordResetEmailQueue
{
    private readonly Channel<string> queue = Channel.CreateBounded<string>(new BoundedChannelOptions(100)
    {
        SingleReader = true,
        FullMode = BoundedChannelFullMode.Wait
    });
    private readonly MemoryCache cooldowns = new(new MemoryCacheOptions { SizeLimit = 10_000 });
    private int disposed;

    public bool IsConfigured => !string.IsNullOrWhiteSpace(smtpOptions.Value.Password)
        && MailAddress.TryCreate(smtpOptions.Value.Username, out _)
        && TryGetBaseUri(out _);

    public bool TryQueue(string email) => queue.Writer.TryWrite(email);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (string email in queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await SendResetEmailAsync(email, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (SmtpException exception)
            {
                string status = Regex.Match(exception.Message, @"\b[245]\.\d{1,3}\.\d{1,3}\b").Value;
                string reason = status switch
                {
                    "5.7.8" => "Gmail không chấp nhận email gửi hoặc mật khẩu ứng dụng. Kiểm tra hai thông tin này thuộc cùng một tài khoản Google.",
                    "5.7.9" => "Gmail yêu cầu mật khẩu ứng dụng. Tạo mật khẩu ứng dụng và lưu lại vào Smtp:Password.",
                    _ when exception is SmtpFailedRecipientException => "Máy chủ không chấp nhận địa chỉ email nhận. Kiểm tra email đã đăng ký.",
                    _ when exception.InnerException is System.Net.Sockets.SocketException => "Không kết nối được máy chủ SMTP. Kiểm tra mạng và cổng gửi thư.",
                    _ when exception.InnerException is System.Security.Authentication.AuthenticationException => "Không thiết lập được kết nối TLS tới máy chủ SMTP.",
                    _ => "Máy chủ SMTP từ chối gửi thư hoặc kết nối bị gián đoạn. Kiểm tra cấu hình Gmail và kết nối mạng."
                };
                logger.LogWarning("Không gửi được email đặt lại mật khẩu. SMTP {SmtpStatus}, mã {EnhancedStatus}: {Reason}",
                    exception.StatusCode, string.IsNullOrEmpty(status) ? "không có" : status, reason);
            }
            catch (OperationCanceledException)
            {
                logger.LogWarning("Gửi email đặt lại mật khẩu quá thời gian chờ 30 giây. Kiểm tra kết nối SMTP.");
            }
            catch (Exception exception)
            {
                // Never log the reset link, SMTP credentials or message contents.
                logger.LogWarning("Không gửi được email đặt lại mật khẩu ({ErrorType}).",
                    exception.GetType().Name);
            }
        }
    }

    private async Task SendResetEmailAsync(string email, CancellationToken stoppingToken)
    {
        if (!IsConfigured || !TryGetBaseUri(out Uri? baseUri))
        {
            logger.LogWarning("Chưa cấu hình gửi email hoặc địa chỉ website đặt lại mật khẩu.");
            return;
        }

        using var scope = scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = await context.NguoiDungs.AsNoTracking()
            .SingleOrDefaultAsync(user => user.Email == email && user.TrangThai, stoppingToken);
        if (user is null || cooldowns.TryGetValue(user.MaNguoiDung, out _))
        {
            return;
        }

        cooldowns.Set(user.MaNguoiDung, true, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1),
            Size = 1
        });

        string code = resetService.CreateToken(user);
        string link = QueryHelpers.AddQueryString(
            new Uri(baseUri!, "Account/ResetPassword").AbsoluteUri, "code", code);
        string safeName = WebUtility.HtmlEncode(user.HoTen);
        string safeLink = WebUtility.HtmlEncode(link);
        var smtp = smtpOptions.Value;
        using var message = new MailMessage
        {
            From = new MailAddress(smtp.Username, smtp.FromName, Encoding.UTF8),
            Subject = "Đặt lại mật khẩu ProfileViet",
            SubjectEncoding = Encoding.UTF8,
            BodyEncoding = Encoding.UTF8,
            IsBodyHtml = true,
            Body = $"""
                <div style="font-family:Arial,sans-serif;background:#f5f8ff;padding:32px;color:#17243b">
                    <div style="max-width:560px;margin:auto;background:white;padding:32px;border-radius:16px">
                        <h1 style="color:#2563eb;font-size:26px">ProfileViet</h1>
                        <h2>Đặt lại mật khẩu</h2>
                        <p>Xin chào {safeName},</p>
                        <p>Bạn đã yêu cầu đặt lại mật khẩu tài khoản ProfileViet.</p>
                        <p style="margin:28px 0"><a href="{safeLink}"
                            style="background:#2563eb;color:white;padding:14px 22px;text-decoration:none;border-radius:8px">
                            Đặt lại mật khẩu</a></p>
                        <p>Liên kết có hiệu lực trong <strong>15 phút</strong> và chỉ dùng được một lần.</p>
                        <p>Nếu nút không mở được, sao chép liên kết sau vào trình duyệt:</p>
                        <p style="word-break:break-all"><a href="{safeLink}">{safeLink}</a></p>
                        <p>Nếu bạn không gửi yêu cầu này, hãy bỏ qua email. Mật khẩu của bạn chưa thay đổi.</p>
                    </div>
                </div>
                """
        };
        message.To.Add(new MailAddress(user.Email));
        using var client = new SmtpClient(smtp.Host, smtp.Port)
        {
            EnableSsl = true,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(smtp.Username, smtp.Password.Replace(" ", string.Empty))
        };
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(30));
        await client.SendMailAsync(message, timeout.Token);
        logger.LogInformation("Đã gửi email đặt lại mật khẩu.");
    }

    private bool TryGetBaseUri(out Uri? uri)
    {
        return Uri.TryCreate(resetOptions.Value.PublicBaseUrl.TrimEnd('/') + "/", UriKind.Absolute, out uri)
            && (uri.Scheme == Uri.UriSchemeHttps
                || environment.IsDevelopment() && uri.Scheme == Uri.UriSchemeHttp)
            && string.IsNullOrEmpty(uri.Query)
            && string.IsNullOrEmpty(uri.Fragment)
            && string.IsNullOrEmpty(uri.UserInfo);
    }

    public override void Dispose()
    {
        if (Interlocked.Exchange(ref disposed, 1) == 0)
        {
            base.Dispose();
            queue.Writer.TryComplete();
            cooldowns.Dispose();
        }
    }
}
