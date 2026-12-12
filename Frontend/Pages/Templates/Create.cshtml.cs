using Frontend.Models;
using Frontend.Models.Api;
using Frontend.Services.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.Templates;

public class CreateModel(TemplateService templateService) : PageModel
{
    [BindProperty]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    public List<TemplateFieldInputModel> Fields { get; set; } = [];

    public void OnGet()
    {
        Fields.Add(new TemplateFieldInputModel
        {
            FieldType = FieldType.Text,
            Order = 0
        });
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            ModelState.AddModelError(nameof(Name), "Укажи название шаблона.");
        }

        if (Fields.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Добавь хотя бы одно поле.");
        }

        if (!ModelState.IsValid)
            return Page();

        var dto = new TemplateToCreateOrUpdateDto
        {
            Name = Name.Trim(),
            Fields = Fields.Select((field, index) => new TemplateFieldDto
            {
                Name = field.Name.Trim(),
                FieldType = field.FieldType,
                IsRequired = field.IsRequired,
                Order = index + 1,
                Settings = field.Settings
            }).ToList()
        };

        await templateService.CreateAsync(dto);

        return RedirectToPage("/Templates/Index");
    }
}