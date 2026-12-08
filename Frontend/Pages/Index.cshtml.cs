using Frontend.Models.Api;
using Frontend.Services.Api;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages;

public class IndexModel(
    EntryService entryService,
    TemplateService templateService) : PageModel
{
    public List<EntryDto> Entries { get; set; } = [];
    public async Task OnGetAsync()
    {
        Entries = await entryService.GetAllAsync();
    }
}