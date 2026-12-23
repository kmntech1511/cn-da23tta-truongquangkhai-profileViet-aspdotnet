using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebTimViec.Data;
using WebTimViec.Models.Admin;

namespace WebTimViec.Controllers.Admin;

[Area("Admin")]
[Authorize(Roles = "QuanTri")]
[Route("Admin/[controller]/[action]")]
public class ThongKeController(AppDbContext context) : Controller
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(int? nam = null, int? thang = null, int trang = 1, CancellationToken cancellationToken = default)
    {
        if (nam is < 1900 or > 9999) nam = null;
        if (thang is < 1 or > 12) thang = null;
        var allUsers = context.NguoiDungs.AsNoTracking()
            .Where(x => x.MaVaiTroNavigation.TenVaiTro == "NguoiTimViec");
        var users = allUsers;
        if (nam.HasValue) users = users.Where(x => x.NgayDangKy.Year == nam.Value);
        if (thang.HasValue) users = users.Where(x => x.NgayDangKy.Month == thang.Value);

        var years = await allUsers.Select(x => x.NgayDangKy.Year).Distinct().ToListAsync(cancellationToken);
        years.Add(DateTime.Now.Year);
        if (nam.HasValue) years.Add(nam.Value);
        int total = await users.CountAsync(cancellationToken);
        int active = await users.CountAsync(x => x.TrangThai, cancellationToken);
        int pages = Math.Max(1, (int)Math.Ceiling(total / (double)ThongKeAdminViewModel.SoNguoiMoiTrang));
        int page = Math.Clamp(trang, 1, pages);
        var months = await users.GroupBy(x => x.NgayDangKy.Month)
            .Select(group => new ThongKeNguoiTimViecTheoThangViewModel { Thang = group.Key, SoLuong = group.Count() })
            .ToListAsync(cancellationToken);
        var model = new ThongKeAdminViewModel
        {
            Nam = nam,
            Thang = thang,
            CacNam = years.Distinct().OrderByDescending(x => x).ToList(),
            Trang = page,
            TongKetQua = total,
            DangHoatDongTrongKy = active,
            ThoiDiemThongKe = DateTime.Now,
            TongNguoiTimViec = await allUsers.CountAsync(cancellationToken),
            NguoiDangHoatDong = await allUsers.CountAsync(x => x.TrangThai, cancellationToken),
            TongHoSo = await context.HoSoTimViecs.CountAsync(cancellationToken),
            HoSoCongKhai = await context.HoSoTimViecs.CountAsync(x => x.CongKhai && x.TrangThai && x.MaNguoiDungNavigation.TrangThai, cancellationToken),
            TongNhomNganh = await context.NhomNganhs.CountAsync(cancellationToken),
            TongNganhNghe = await context.NganhNghes.CountAsync(cancellationToken),
            TongKyNang = await context.KyNangs.CountAsync(cancellationToken),
            TongBangCap = await context.BangCaps.CountAsync(cancellationToken),
            TongChungChi = await context.ChungChis.CountAsync(cancellationToken),
            NguoiTimViecTheoThang = Enumerable.Range(1, 12).Where(month => !thang.HasValue || month == thang.Value)
                .Select(month => new ThongKeNguoiTimViecTheoThangViewModel
                {
                    Thang = month,
                    SoLuong = months.FirstOrDefault(x => x.Thang == month)?.SoLuong ?? 0
                }).ToList(),
            NguoiDung = await users.OrderByDescending(x => x.NgayDangKy).ThenByDescending(x => x.MaNguoiDung)
                .Skip((page - 1) * ThongKeAdminViewModel.SoNguoiMoiTrang).Take(ThongKeAdminViewModel.SoNguoiMoiTrang)
                .Select(x => new NguoiTimViecItemViewModel
                {
                    HoTen = x.HoTen, TenDangNhap = x.TenDangNhap, Email = x.Email,
                    NgayDangKy = x.NgayDangKy, TrangThai = x.TrangThai
                }).ToListAsync(cancellationToken),
            HoSoTheoNhomNganh = await context.NhomNganhs.AsNoTracking()
                .Select(group => new ThongKeNhomNganhItemViewModel
                {
                    TenNhomNganh = group.TenNhomNganh,
                    SoLuongHoSo = group.NganhNghes.SelectMany(industry => industry.MaHoSos)
                        .Select(resume => resume.MaHoSo).Distinct().Count()
                }).OrderByDescending(x => x.SoLuongHoSo).ThenBy(x => x.TenNhomNganh).ToListAsync(cancellationToken)
        };
        return View(model);
    }
}
