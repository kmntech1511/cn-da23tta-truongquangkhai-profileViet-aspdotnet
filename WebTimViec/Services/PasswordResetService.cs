using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using WebTimViec.Models.Entities;

namespace WebTimViec.Services;

public class PasswordResetService(IDataProtectionProvider provider)
{
    public static readonly TimeSpan TokenLifetime = TimeSpan.FromMinutes(15);
    private readonly ITimeLimitedDataProtector protector = provider
        .CreateProtector("ProfileViet.PasswordReset.v1")
        .ToTimeLimitedDataProtector();

    public string CreateToken(NguoiDung user)
    {
        var ticket = new PasswordResetTicket(
            user.MaNguoiDung, user.Email, PasswordService.GetSecurityStamp(user.MatKhau));
        return protector.Protect(JsonSerializer.Serialize(ticket), TokenLifetime);
    }

    public bool TryReadToken(string? code, [NotNullWhen(true)] out PasswordResetTicket? ticket)
    {
        ticket = null;
        if (string.IsNullOrWhiteSpace(code) || code.Length > 4096)
        {
            return false;
        }

        try
        {
            ticket = JsonSerializer.Deserialize<PasswordResetTicket>(protector.Unprotect(code));
            return ticket is { UserId: > 0, Email.Length: > 0 and <= 150, SecurityStamp.Length: 64 };
        }
        catch (Exception exception) when (exception is CryptographicException
            or JsonException or FormatException or ArgumentException)
        {
            ticket = null;
            return false;
        }
    }

    public bool IsValidFor(PasswordResetTicket ticket, NguoiDung? user)
    {
        return user is { TrangThai: true }
            && ticket.UserId == user.MaNguoiDung
            && string.Equals(ticket.Email, user.Email, StringComparison.OrdinalIgnoreCase)
            && PasswordService.MatchesSecurityStamp(ticket.SecurityStamp, user.MatKhau);
    }
}

public sealed record PasswordResetTicket(int UserId, string Email, string SecurityStamp);
