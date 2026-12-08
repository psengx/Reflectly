using Frontend.Models.Api;
using Frontend.Services.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.Templates;

public class IndexModel(TemplateService templateService) : PageModel
{
    public List<TemplateDto> Templates { get; set; } = [];

    public async Task OnGetAsync()
    {
        List<TemplateDto> templates = await templateService.GetAllAsync();

        Templates = (await templateService.GetAllAsync())
            .OrderBy(t => t.IsArchived)
            .ThenByDescending(t => t.CreatedAt)
            .ToList();
    }

    public async Task<IActionResult> OnPostArchiveAsync(Guid id)
    {
        await templateService.ArchiveAsync(id);

        return RedirectToPage();
    }
    public async Task<IActionResult> OnPostUnarchiveAsync(Guid id)
    {
        await templateService.UnarchiveAsync(id);

        return RedirectToPage();
    }
}