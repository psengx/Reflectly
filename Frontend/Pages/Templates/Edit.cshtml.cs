using Frontend.Models;
using Frontend.Models.Api;
using Frontend.Services.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.Templates;

public class EditModel(TemplateService templateService) : PageModel
{
    [BindProperty]
    public Guid Id { get; set; }

    [BindProperty]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    public List<TemplateFieldInputModel> Fields { get; set; } = [];

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var template = await templateService.GetByIdAsync(id);

        if (template == null || template.IsArchived)
            return NotFound();

        Id = template.Id;
        Name = template.Name;

        Fields = template.Fields
            .OrderBy(f => f.Order)
            .Select(f => new TemplateFieldInputModel
            {
                Id = f.Id,
                Name = f.Name,
                FieldType = f.FieldType,
                IsRequired = f.IsRequired,
                Order = f.Order,
                Settings = f.Settings
            })
            .ToList();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
            ModelState.AddModelError(nameof(Name), "Укажи название шаблона.");

        if (Fields.Count == 0)
            ModelState.AddModelError(string.Empty, "Добавь хотя бы одно поле.");

        if (!ModelState.IsValid)
            return Page();

        var dto = new TemplateToCreateOrUpdateDto
        {
            Name = Name.Trim(),
            Fields = Fields.Select((field, index) => new TemplateFieldDto
            {
                Id = field.Id,
                Name = field.Name.Trim(),
                FieldType = field.FieldType,
                IsRequired = field.IsRequired,
                Order = index + 1,
                Settings = field.Settings
            }).ToList()
        };

        var result = await templateService.UpdateAsync(Id, dto);

        if (result == null)
            return NotFound();

        return RedirectToPage("/Templates/Index");
    }
}