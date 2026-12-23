using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebTimViec.Data;
using WebTimViec.Models.Admin;

namespace WebTimViec.Controllers.Admin;

[Area("Admin")]
[Authorize(Roles = "QuanTri")]
[Route("Admin/[controller]/[action]")]
public class HoSoAdminController(AppDbContext context) : Controller
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(string? tuKhoa, bool? trangThai, int trang = 1, CancellationToken cancellationToken = default)
    {
        var allUsers = context.NguoiDungs.AsNoTracking()
            .Where(x => x.MaVaiTroNavigation.TenVaiTro == "NguoiTimViec");
        int total = await allUsers.CountAsync(cancellationToken);
        int active = await allUsers.CountAsync(x => x.TrangThai, cancellationToken);
        var query = allUsers;
        string? keyword = string.IsNullOrWhiteSpace(tuKhoa) ? null : tuKhoa.Trim();

        if (keyword is not null)
        {
            query = query.Where(x => x.HoTen.Contains(keyword)
                || x.TenDangNhap.Contains(keyword)
                || x.Email.Contains(keyword));
        }

        if (trangThai.HasValue)
        {
            query = query.Where(x => x.TrangThai == trangThai.Value);
        }

        int resultCount = await query.CountAsync(cancellationToken);
        int pageCount = Math.Max(1, (int)Math.Ceiling(resultCount / (double)NguoiTimViecAdminViewModel.SoNguoiMoiTrang));
        int page = Math.Clamp(trang, 1, pageCount);
        var users = await query
            .OrderByDescending(x => x.NgayDangKy)
            .ThenByDescending(x => x.MaNguoiDung)
            .Skip((page - 1) * NguoiTimViecAdminViewModel.SoNguoiMoiTrang)
            .Take(NguoiTimViecAdminViewModel.SoNguoiMoiTrang)
            .Select(x => new NguoiTimViecItemViewModel
            {
                MaNguoiDung = x.MaNguoiDung,
                TenDangNhap = x.TenDangNhap,
                HoTen = x.HoTen,
                Email = x.Email,
                Sdt = x.Sdt,
                NgayDangKy = x.NgayDangKy,
                LanDangNhapCuoi = x.LanDangNhapCuoi,
                TrangThai = x.TrangThai,
                SoLuongHoSo = x.HoSoTimViecs.Count
            })
            .ToListAsync(cancellationToken);

        return View(new NguoiTimViecAdminViewModel
        {
            TuKhoa = keyword,
            TrangThai = trangThai,
            Trang = page,
            TongKetQua = resultCount,
            TongNguoiDung = total,
            DangHoatDong = active,
            NguoiDung = users
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id, string? tuKhoa, bool? trangThai, int trang = 1, bool? trangThaiMoi = null, CancellationToken cancellationToken = default)
    {
        if (!trangThaiMoi.HasValue) return BadRequest();
        var user = await context.NguoiDungs
            .FirstOrDefaultAsync(x => x.MaNguoiDung == id && x.MaVaiTroNavigation.TenVaiTro == "NguoiTimViec", cancellationToken);

        if (user is null)
        {
            return NotFound();
        }

        user.TrangThai = trangThaiMoi.Value;
        try
        {
            await context.SaveChangesAsync(cancellationToken);
            TempData["SuccessMessage"] = user.TrangThai ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = "Chưa cập nhật được trạng thái. Vui lòng tải lại trang và thử lại.";
        }

        return RedirectToAction(nameof(Index), null, new { tuKhoa = tuKhoa?.Trim(), trangThai, trang = Math.Max(1, trang) }, "jobseeker-results");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string? tuKhoa, bool? trangThai, int trang = 1, CancellationToken cancellationToken = default)
    {
        var user = await context.NguoiDungs.Include(x => x.HoSoTimViecs)
            .FirstOrDefaultAsync(x => x.MaNguoiDung == id && x.MaVaiTroNavigation.TenVaiTro == "NguoiTimViec", cancellationToken);
        if (user is null) return NotFound();

        context.HoSoTimViecs.RemoveRange(user.HoSoTimViecs);
        context.NguoiDungs.Remove(user);
        try
        {
            // Save both deletions together; resume contents cascade in the database.
            await context.SaveChangesAsync(cancellationToken);
            TempData["SuccessMessage"] = $"Đã xóa tài khoản “{user.TenDangNhap}” và các hồ sơ liên quan.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = "Chưa thể xóa tài khoản. Vui lòng tải lại trang và thử lại.";
        }

        return RedirectToAction(nameof(Index), null, new { tuKhoa = tuKhoa?.Trim(), trangThai, trang = Math.Max(1, trang) }, "jobseeker-results");
    }
}
