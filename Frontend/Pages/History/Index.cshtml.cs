using Frontend.Models.Api;
using Frontend.Services.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.History;

public class IndexModel(
    EntryService entryService,
    TemplateService templateService) : PageModel
{
    public List<EntryDto> Entries { get; set; } = [];
    public List<TemplateDto> Templates { get; set; } = [];

    [BindProperty(SupportsGet = true)]
    public Guid? TemplateId { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? From { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? To { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool SortDescending { get; set; } = true;

    public async Task OnGetAsync()
    {
        Templates = await templateService.GetAllAsync();

        Entries = await entryService.GetAllAsync(new EntryFiltersDto
        {
            TemplateId = TemplateId,
            From = From,
            To = To,
            SortDescending = SortDescending
        });
    }

    public async Task<IActionResult> OnPostResetAsync()
    {
        return RedirectToPage();
    }
}