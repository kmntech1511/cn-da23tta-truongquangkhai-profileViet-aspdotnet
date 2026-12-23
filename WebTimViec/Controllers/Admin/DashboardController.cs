using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebTimViec.Data;
using WebTimViec.Models.Admin;
using WebTimViec.Models.HoSo;

namespace WebTimViec.Controllers.Admin;

[Area("Admin")]
[Authorize(Roles = "QuanTri")]
[Route("Admin/[controller]/[action]")]
public class DashboardController(AppDbContext context) : Controller
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken, string? tenDangNhap = null, int trangHoSo = 1, int? maNguoiDung = null)
    {
        var now = DateTime.Now;
        var monthStart = new DateTime(now.Year, now.Month, 1);
        var nextMonth = monthStart.AddMonths(1);
        var jobSeekers = context.NguoiDungs.AsNoTracking()
            .Where(user => user.MaVaiTroNavigation.TenVaiTro == "NguoiTimViec");
        string? keyword = string.IsNullOrWhiteSpace(tenDangNhap) ? null : tenDangNhap.Trim();
        var resumes = context.HoSoTimViecs.AsNoTracking();
        if (maNguoiDung.HasValue)
        {
            resumes = resumes.Where(resume => resume.MaNguoiDung == maNguoiDung.Value);
        }
        if (keyword is not null)
        {
            resumes = resumes.Where(resume => resume.MaNguoiDungNavigation.TenDangNhap.Contains(keyword));
        }
        int resultCount = await resumes.CountAsync(cancellationToken);
        int pageCount = Math.Max(1, (int)Math.Ceiling(resultCount / (double)DashboardViewModel.SoHoSoMoiTrang));
        int page = Math.Clamp(trangHoSo, 1, pageCount);

        var model = new DashboardViewModel
        {
            ThoiDiemThongKe = now,
            TenDangNhapTimKiem = keyword,
            MaNguoiDung = maNguoiDung,
            TrangHoSo = page,
            TongHoSoKetQua = resultCount,
            TongNguoiTimViec = await jobSeekers.CountAsync(cancellationToken),
            TongHoSo = await context.HoSoTimViecs.CountAsync(cancellationToken),
            HoSoCongKhai = await context.HoSoTimViecs.CountAsync(
                resume => resume.CongKhai && resume.TrangThai && resume.MaNguoiDungNavigation.TrangThai,
                cancellationToken),
            TongNhomNganh = await context.NhomNganhs.CountAsync(cancellationToken),
            TongNganhNghe = await context.NganhNghes.CountAsync(cancellationToken),
            NguoiTimViecMoiTrongThang = await jobSeekers.CountAsync(
                user => user.NgayDangKy >= monthStart && user.NgayDangKy < nextMonth, cancellationToken),
            HoSoMoiTrongThang = await context.HoSoTimViecs.CountAsync(
                resume => resume.NgayTao >= monthStart && resume.NgayTao < nextMonth, cancellationToken),
            NhomNganhDangHien = await context.NhomNganhs.CountAsync(group => group.TrangThai, cancellationToken),
            NganhNgheDangHien = await context.NganhNghes.CountAsync(industry => industry.TrangThai, cancellationToken),
            HoSoMoiNhat = await resumes
                .OrderByDescending(resume => resume.NgayTao)
                .ThenByDescending(resume => resume.MaHoSo)
                .Skip((page - 1) * DashboardViewModel.SoHoSoMoiTrang)
                .Take(DashboardViewModel.SoHoSoMoiTrang)
                .Select(resume => new DashboardRecentResume(
                    resume.MaHoSo,
                    resume.TieuDe,
                    resume.MaNguoiDungNavigation.HoTen,
                    resume.MaNguoiDungNavigation.TenDangNhap,
                    resume.NgayTao,
                    resume.CongKhai && resume.TrangThai && resume.MaNguoiDungNavigation.TrangThai))
                .ToListAsync(cancellationToken),
            TaiKhoanMoiNhat = await jobSeekers
                .OrderByDescending(user => user.NgayDangKy)
                .ThenByDescending(user => user.MaNguoiDung)
                .Take(5)
                .Select(user => new DashboardRecentUser(user.HoTen, user.TenDangNhap, user.NgayDangKy, user.TrangThai))
                .ToListAsync(cancellationToken)
        };

        return View(model);
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> ResumeDetails(int id, string? tenDangNhap = null, int trangHoSo = 1, CancellationToken cancellationToken = default, int? maNguoiDung = null)
    {
        var resume = await context.HoSoTimViecs.AsNoTracking().AsSplitQuery()
            .Include(x => x.MaNguoiDungNavigation)
            .Include(x => x.KinhNghiemLamViecs)
            .Include(x => x.CoKyNangs).ThenInclude(x => x.MaKyNangNavigation)
            .Include(x => x.CoBangCaps).ThenInclude(x => x.MaBangCapNavigation)
            .Include(x => x.DatChungChis).ThenInclude(x => x.MaChungChiNavigation)
            .Include(x => x.MaNganhs)
            .SingleOrDefaultAsync(x => x.MaHoSo == id, cancellationToken);
        if (resume is null) return NotFound();

        ViewData["IsAdminView"] = true;
        ViewData["BodyClass"] = "admin-dashboard-page admin-resume-page";
        ViewData["ResumeOwnerUsername"] = resume.MaNguoiDungNavigation.TenDangNhap;
        ViewData["TenDangNhapTimKiem"] = tenDangNhap?.Trim();
        ViewData["TrangHoSo"] = Math.Max(1, trangHoSo);
        ViewData["MaNguoiDung"] = maNguoiDung;
        return View("~/Views/HoSo/Details.cshtml", HoSoDetailViewModel.FromResume(resume));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteResume(int id, string? tenDangNhap = null, int trangHoSo = 1, CancellationToken cancellationToken = default, int? maNguoiDung = null)
    {
        var resume = await context.HoSoTimViecs.SingleOrDefaultAsync(x => x.MaHoSo == id, cancellationToken);
        if (resume is null) return NotFound();

        // The resume's foreign keys cascade to its content, not to the account or shared catalogs.
        context.HoSoTimViecs.Remove(resume);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
            TempData["SuccessMessage"] = "Đã xóa hồ sơ và nội dung liên quan.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = "Chưa thể xóa hồ sơ. Vui lòng tải lại trang và thử lại.";
        }

        return RedirectToAction(nameof(Index), null, new { tenDangNhap = tenDangNhap?.Trim(), trangHoSo = Math.Max(1, trangHoSo), maNguoiDung }, "dashboard-resumes");
    }
}
