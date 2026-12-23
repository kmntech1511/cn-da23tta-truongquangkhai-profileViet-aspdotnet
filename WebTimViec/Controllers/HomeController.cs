using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebTimViec.Data;
using WebTimViec.Models;
using WebTimViec.Models.HoSo;
using WebTimViec.Models.ViewModels;

namespace WebTimViec.Controllers;

public class HomeController(AppDbContext context) : Controller
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(int? nhomNganh, int trang = 1, CancellationToken cancellationToken = default)
    {
        const int pageSize = 3;
        var groups = await context.NhomNganhs.AsNoTracking()
            .Where(group => group.TrangThai)
            .OrderBy(group => group.TenNhomNganh)
            .Select(group => new HomeIndustryGroup(group.MaNhomNganh, group.TenNhomNganh, group.MoTa, group.HinhAnhSmall))
            .ToListAsync(cancellationToken);

        var selectedGroup = groups.Find(group => group.Id == nhomNganh);
        var query = PublicResumes(selectedGroup?.Id);
        int resultCount = await query.CountAsync(cancellationToken);
        int pageCount = (int)Math.Ceiling(resultCount / (double)pageSize);
        int page = Math.Clamp(trang, 1, Math.Max(1, pageCount));
        var resumes = await query
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return View(new HomeIndexViewModel(groups, selectedGroup, resumes, page, pageCount));
    }

    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> PublicResume(int id)
    {
        var resume = await VisibleResumes()
            .AsSplitQuery()
            .Include(x => x.MaNguoiDungNavigation)
            .Include(x => x.KinhNghiemLamViecs)
            .Include(x => x.CoKyNangs).ThenInclude(x => x.MaKyNangNavigation)
            .Include(x => x.CoBangCaps).ThenInclude(x => x.MaBangCapNavigation)
            .Include(x => x.DatChungChis).ThenInclude(x => x.MaChungChiNavigation)
            .Include(x => x.MaNganhs)
            .SingleOrDefaultAsync(x => x.MaHoSo == id);

        if (resume is null) return NotFound();

        return View("~/Views/HoSo/Details.cshtml", HoSoDetailViewModel.FromResume(resume, isPublicView: true));
    }

    private IQueryable<WebTimViec.Models.Entities.HoSoTimViec> VisibleResumes()
    {
        return context.HoSoTimViecs.AsNoTracking()
            .Where(x => x.CongKhai && x.TrangThai && x.MaNguoiDungNavigation.TrangThai);
    }

    private IQueryable<PublicResumeViewModel> PublicResumes(int? groupId = null)
    {
        var resumes = VisibleResumes();
        if (groupId is int id)
        {
            resumes = resumes.Where(resume => resume.CongKhaiChiTiet &&
                resume.MaNganhs.Any(industry => industry.TrangThai &&
                    industry.MaNhomNganh == id && industry.MaNhomNganhNavigation.TrangThai));
        }

        return resumes
            .Select(x => new PublicResumeViewModel
            {
                Id = x.MaHoSo,
                HoTen = x.MaNguoiDungNavigation.HoTen,
                AvatarUrl = x.MaNguoiDungNavigation.AnhDaiDienSmall,
                TieuDe = x.TieuDe,
                DiaDiem = x.DiaDiemMongMuon,
                HinhThuc = x.HinhThucLamViec,
                GioiThieu = x.GioiThieuBanThan,
                TruongDaoTao = x.CoBangCaps
                    .Where(d => x.CongKhaiChiTiet && d.MaBangCapNavigation.TrangThai &&
                        d.TruongDaoTao != null && d.TruongDaoTao.Trim() != "")
                    .OrderByDescending(d => d.NamTotNghiep)
                    .ThenBy(d => d.MaBangCap)
                    .Select(d => d.TruongDaoTao)
                    .FirstOrDefault(),
                ChungChiTomTat = x.DatChungChis
                    .Where(c => x.CongKhaiChiTiet && c.MaChungChiNavigation.TrangThai)
                    .OrderByDescending(c => c.NgayCap)
                    .ThenBy(c => c.MaChungChi)
                    .Select(c => c.MaChungChiNavigation.TenChungChi)
                    .Take(2)
                    .ToList(),
                KyNangs = x.CoKyNangs
                    .Where(skill => skill.MaKyNangNavigation.TrangThai)
                    .OrderBy(skill => skill.MaKyNangNavigation.TenKyNang)
                    .Select(skill => skill.MaKyNangNavigation.TenKyNang)
                    .ToList()
            });
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
