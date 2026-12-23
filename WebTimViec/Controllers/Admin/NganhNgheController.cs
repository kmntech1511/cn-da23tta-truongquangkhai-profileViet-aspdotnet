using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebTimViec.Data;
using WebTimViec.Models.Admin;
using WebTimViec.Models.Entities;
using WebTimViec.Services;

namespace WebTimViec.Controllers.Admin;

[Area("Admin")]
[Authorize(Roles = "QuanTri")]
[Route("Admin/[controller]/[action]")]
public class NganhNgheController(AppDbContext context, IWebHostEnvironment environment) : Controller
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(string? tuKhoa, bool? trangThai, bool ketQua, CancellationToken cancellationToken)
    {
        string? keyword = tuKhoa?.Trim();
        var query = context.NganhNghes.AsNoTracking();
        if (!string.IsNullOrEmpty(keyword))
        {
            query = query.Where(industry => industry.TenNganh.Contains(keyword));
        }

        if (trangThai.HasValue)
        {
            query = query.Where(industry => industry.TrangThai == trangThai.Value);
        }

        var industries = await query
            .OrderBy(x => x.MaNhomNganhNavigation.TenNhomNganh)
            .ThenBy(x => x.TenNganh)
            .Select(x => new NganhNgheListItem(
                x.MaNganh, x.TenNganh, x.MaNhomNganhNavigation.TenNhomNganh,
                x.MoTa, x.MaHoSos.Count, x.TrangThai))
            .ToListAsync(cancellationToken);

        ViewData["TuKhoa"] = keyword;
        ViewData["TrangThai"] = trangThai;
        return ketQua ? PartialView("_IndustryRows", industries) : View(industries);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadGroupsAsync();
        return View(new NganhNgheAdminViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> Create(NganhNgheAdminViewModel model)
    {
        await LoadGroupsAsync();

        var extension = await ValidateImageAsync(model.AnhTaiLen);
        if (ModelState.IsValid && await context.NganhNghes.AnyAsync(x => x.MaNhomNganh == model.MaNhomNganh && x.TenNganh == model.TenNganh.Trim()))
        {
            ModelState.AddModelError(nameof(model.TenNganh), "Tên ngành nghề đã tồn tại trong nhóm ngành này.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var industry = new NganhNghe
        {
            MaNhomNganh = model.MaNhomNganh,
            TenNganh = model.TenNganh.Trim(),
            MoTa = Clean(model.MoTa),
            HinhAnhSmall = Clean(model.HinhAnhSmall),
            TrangThai = model.TrangThai,
            NgayTao = DateTime.Now
        };
        context.NganhNghes.Add(industry);

        await SaveIndustryAsync(industry, model.AnhTaiLen, extension);
        TempData["SuccessMessage"] = "Đã thêm ngành nghề.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var industry = await context.NganhNghes.FindAsync(id);

        if (industry is null)
        {
            return NotFound();
        }

        await LoadGroupsAsync();
        return View(ToViewModel(industry));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> Edit(NganhNgheAdminViewModel model)
    {
        var industry = await context.NganhNghes.FindAsync(model.MaNganh);

        if (industry is null)
        {
            return NotFound();
        }

        await LoadGroupsAsync();

        var extension = await ValidateImageAsync(model.AnhTaiLen);
        if (ModelState.IsValid && await context.NganhNghes.AnyAsync(x => x.MaNganh != model.MaNganh && x.MaNhomNganh == model.MaNhomNganh && x.TenNganh == model.TenNganh.Trim()))
        {
            ModelState.AddModelError(nameof(model.TenNganh), "Tên ngành nghề đã tồn tại trong nhóm ngành này.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        industry.MaNhomNganh = model.MaNhomNganh;
        industry.TenNganh = model.TenNganh.Trim();
        industry.MoTa = Clean(model.MoTa);
        industry.HinhAnhSmall = Clean(model.HinhAnhSmall);
        industry.TrangThai = model.TrangThai;

        await SaveIndustryAsync(industry, model.AnhTaiLen, extension);
        TempData["SuccessMessage"] = "Đã cập nhật ngành nghề.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var industry = await context.NganhNghes.FindAsync(id);

        if (industry is null)
        {
            return NotFound();
        }

        industry.TrangThai = !industry.TrangThai;
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = industry.TrangThai ? "Đã bật ngành nghề." : "Đã ẩn ngành nghề.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var industry = await context.NganhNghes
            .Include(x => x.MaHoSos)
            .FirstOrDefaultAsync(x => x.MaNganh == id);

        if (industry is null)
        {
            return NotFound();
        }

        if (industry.MaHoSos.Count > 0)
        {
            TempData["ErrorMessage"] = "Không thể xóa ngành nghề đang được sử dụng trong hồ sơ.";
            return RedirectToAction(nameof(Index));
        }

        context.NganhNghes.Remove(industry);
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã xóa ngành nghề.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadGroupsAsync()
    {
        ViewBag.NhomNganhs = await context.NhomNganhs
            .Where(x => x.TrangThai)
            .OrderBy(x => x.TenNhomNganh)
            .ToListAsync();
    }

    private static NganhNgheAdminViewModel ToViewModel(NganhNghe industry) => new()
    {
        MaNganh = industry.MaNganh,
        MaNhomNganh = industry.MaNhomNganh,
        TenNganh = industry.TenNganh,
        MoTa = industry.MoTa,
        HinhAnhSmall = industry.HinhAnhSmall,
        TrangThai = industry.TrangThai
    };

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private async Task<string?> ValidateImageAsync(IFormFile? file)
    {
        if (file is null)
        {
            return null;
        }

        var extension = await ImageUpload.GetExtensionAsync(file);
        if (extension is null)
        {
            ModelState.AddModelError(nameof(NganhNgheAdminViewModel.AnhTaiLen), "Chọn ảnh PNG, JPEG hoặc WebP tối đa 2 MB.");
        }

        return extension;
    }

    private async Task SaveIndustryAsync(NganhNghe industry, IFormFile? file, string? extension)
    {
        string? savedPath = null;
        try
        {
            if (file is not null && extension is not null)
            {
                var fileName = $"{Guid.NewGuid():N}{extension}";
                var folder = Path.Combine(environment.WebRootPath, "uploads", "industries");
                Directory.CreateDirectory(folder);
                savedPath = Path.Combine(folder, fileName);
                await using (var output = System.IO.File.Create(savedPath))
                {
                    await file.CopyToAsync(output);
                }

                industry.HinhAnhSmall = $"/uploads/industries/{fileName}";
            }

            await context.SaveChangesAsync();
        }
        catch
        {
            if (savedPath is not null)
            {
                System.IO.File.Delete(savedPath);
            }

            throw;
        }
    }
}
