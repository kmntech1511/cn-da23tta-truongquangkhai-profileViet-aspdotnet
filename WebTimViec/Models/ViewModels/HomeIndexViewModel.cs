using WebTimViec.Models.HoSo;

namespace WebTimViec.Models.ViewModels;

public sealed record HomeIndustryGroup(int Id, string Name, string? Description, string? ImageUrl = null);

public sealed record HomeIndexViewModel(
    IReadOnlyList<HomeIndustryGroup> Groups,
    HomeIndustryGroup? SelectedGroup,
    IReadOnlyList<PublicResumeViewModel> Resumes,
    int Page,
    int PageCount);
