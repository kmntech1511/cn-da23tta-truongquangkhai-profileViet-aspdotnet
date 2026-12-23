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
public class NhomNganhController(AppDbContext context, IWebHostEnvironment environment) : Controller
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(string? tuKhoa, bool? trangThai, bool ketQua, CancellationToken cancellationToken)
    {
        string? keyword = tuKhoa?.Trim();
        var query = context.NhomNganhs.AsNoTracking();
        if (!string.IsNullOrEmpty(keyword))
        {
            query = query.Where(group => group.TenNhomNganh.Contains(keyword));
        }

        if (trangThai.HasValue)
        {
            query = query.Where(group => group.TrangThai == trangThai.Value);
        }

        var groups = await query
            .Include(x => x.NganhNghes)
            .OrderBy(x => x.TenNhomNganh)
            .ToListAsync(cancellationToken);

        ViewData["TuKhoa"] = keyword;
        ViewData["TrangThai"] = trangThai;
        if (ketQua)
        {
            return PartialView("_GroupRows", groups);
        }

        return View(groups);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new NhomNganhAdminViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> Create(NhomNganhAdminViewModel model)
    {
        var extension = await ValidateImageAsync(model.AnhTaiLen);
        if (ModelState.IsValid && await context.NhomNganhs.AnyAsync(x => x.TenNhomNganh == model.TenNhomNganh.Trim()))
        {
            ModelState.AddModelError(nameof(model.TenNhomNganh), "Tên nhóm ngành đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var group = new NhomNganh
        {
            TenNhomNganh = model.TenNhomNganh.Trim(),
            MoTa = string.IsNullOrWhiteSpace(model.MoTa) ? null : model.MoTa.Trim(),
            HinhAnhSmall = string.IsNullOrWhiteSpace(model.HinhAnhSmall) ? null : model.HinhAnhSmall.Trim(),
            TrangThai = model.TrangThai,
            NgayTao = DateTime.Now
        };
        context.NhomNganhs.Add(group);

        await SaveGroupAsync(group, model.AnhTaiLen, extension);
        TempData["SuccessMessage"] = "Đã thêm nhóm ngành.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var group = await context.NhomNganhs.FindAsync(id);

        if (group is null)
        {
            return NotFound();
        }

        return View(new NhomNganhAdminViewModel
        {
            MaNhomNganh = group.MaNhomNganh,
            TenNhomNganh = group.TenNhomNganh,
            MoTa = group.MoTa,
            HinhAnhSmall = group.HinhAnhSmall,
            TrangThai = group.TrangThai
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> Edit(NhomNganhAdminViewModel model)
    {
        var group = await context.NhomNganhs.FindAsync(model.MaNhomNganh);

        if (group is null)
        {
            return NotFound();
        }

        var extension = await ValidateImageAsync(model.AnhTaiLen);
        if (ModelState.IsValid && await context.NhomNganhs.AnyAsync(x => x.MaNhomNganh != model.MaNhomNganh && x.TenNhomNganh == model.TenNhomNganh.Trim()))
        {
            ModelState.AddModelError(nameof(model.TenNhomNganh), "Tên nhóm ngành đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        group.TenNhomNganh = model.TenNhomNganh.Trim();
        group.MoTa = string.IsNullOrWhiteSpace(model.MoTa) ? null : model.MoTa.Trim();
        group.HinhAnhSmall = string.IsNullOrWhiteSpace(model.HinhAnhSmall) ? null : model.HinhAnhSmall.Trim();
        group.TrangThai = model.TrangThai;

        await SaveGroupAsync(group, model.AnhTaiLen, extension);
        TempData["SuccessMessage"] = "Đã cập nhật nhóm ngành.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var group = await context.NhomNganhs.FindAsync(id);

        if (group is null)
        {
            return NotFound();
        }

        group.TrangThai = !group.TrangThai;
        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = group.TrangThai
            ? "Đã bật nhóm ngành."
            : "Đã ẩn nhóm ngành.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var group = await context.NhomNganhs
            .Include(x => x.NganhNghes)
            .FirstOrDefaultAsync(x => x.MaNhomNganh == id);

        if (group is null)
        {
            return NotFound();
        }

        if (group.NganhNghes.Count > 0)
        {
            TempData["ErrorMessage"] = "Không thể xóa nhóm ngành đang có ngành nghề. Bạn hãy xóa hoặc chuyển các ngành nghề trước.";
            return RedirectToAction(nameof(Index));
        }

        context.NhomNganhs.Remove(group);
        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã xóa nhóm ngành.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<string?> ValidateImageAsync(IFormFile? file)
    {
        if (file is null)
        {
            return null;
        }

        var extension = await ImageUpload.GetExtensionAsync(file);
        if (extension is null)
        {
            ModelState.AddModelError(nameof(NhomNganhAdminViewModel.AnhTaiLen), "Chọn ảnh PNG, JPEG hoặc WebP tối đa 2 MB.");
        }

        return extension;
    }

    private async Task SaveGroupAsync(NhomNganh group, IFormFile? file, string? extension)
    {
        string? savedPath = null;
        try
        {
            if (file is not null && extension is not null)
            {
                var fileName = $"{Guid.NewGuid():N}{extension}";
                var directory = Path.Combine(environment.WebRootPath, "uploads", "industry-groups");
                Directory.CreateDirectory(directory);
                savedPath = Path.Combine(directory, fileName);
                await using (var output = System.IO.File.Create(savedPath))
                {
                    await file.CopyToAsync(output);
                }

                group.HinhAnhSmall = $"/uploads/industry-groups/{fileName}";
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
