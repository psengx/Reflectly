
using System.Text.Json;
using Frontend.Models.Api;
using Frontend.Services.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.Entries;

public class CreateModel(
    EntryService entryService,
    TemplateService templateService) : PageModel
{
    public List<TemplateDto> Templates { get; set; } = [];

    public TemplateDto? SelectedTemplate { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? TemplateId { get; set; }

    [BindProperty]
    public Dictionary<Guid, string> Answers { get; set; } = [];

    public async Task<IActionResult> OnGetAsync()
    {
        await LoadTemplatesAsync();

        if (TemplateId.HasValue)
        {
            SelectedTemplate = Templates.FirstOrDefault(
                t => t.Id == TemplateId.Value);

            if (SelectedTemplate == null)
                return NotFound();

            InitializeAnswers(SelectedTemplate.Fields);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadTemplatesAsync();

        if (!TemplateId.HasValue)
            return NotFound();

        SelectedTemplate = Templates.FirstOrDefault(
            t => t.Id == TemplateId.Value);

        if (SelectedTemplate == null)
            return NotFound();

        ValidateAnswers(SelectedTemplate.Fields);

        if (!ModelState.IsValid)
            return Page();

        EntryDto result = await entryService.CreateAsync(
            new EntryToCreateDto
            {
                TemplateId = TemplateId.Value,
                Answers = ConvertAnswers(SelectedTemplate.Fields)
            });

        return RedirectToPage("/Entries/Details", new { id = result.Id });
    }

    private async Task LoadTemplatesAsync()
    {
        Templates = (await templateService.GetAllAsync())
            .Where(t => !t.IsArchived)
            .OrderByDescending(t => t.CreatedAt)
            .ToList();
    }

    private void InitializeAnswers(List<TemplateFieldDto> fields)
    {
        foreach (TemplateFieldDto field in fields)
        {
            if (field.Id.HasValue && !Answers.ContainsKey(field.Id.Value))
                Answers[field.Id.Value] = field.FieldType == 1 ? "[]" : "";
        }
    }
    private Dictionary<Guid, JsonElement> ConvertAnswers(
        List<TemplateFieldDto> fields)
    {
        Dictionary<Guid, JsonElement> result = [];

        foreach (TemplateFieldDto field in fields)
        {
            if (!field.Id.HasValue)
                continue;

            Answers.TryGetValue(field.Id.Value, out string? answer);

            answer ??= "";

            
            string? answer = Answers[field.Id.Value] ?? "";
            
            JsonElement value = field.FieldType switch
            {
                1 => JsonDocument.Parse(
                    string.IsNullOrWhiteSpace(answer) ? "[]" : answer
                ).RootElement.Clone(),

                3 => JsonSerializer.SerializeToElement(
                    bool.TryParse(answer, out bool toggle) && toggle
                ),

                _ => JsonSerializer.SerializeToElement(answer)
            };

            result[field.Id.Value] = value;
        }

        return result;
    }

    private void ValidateAnswers(List<TemplateFieldDto> fields)
    {
        foreach (TemplateFieldDto field in fields)
        {
            if (!field.Id.HasValue || !field.IsRequired)
                continue;

            Answers.TryGetValue(field.Id.Value, out string? answer);

            bool isEmpty = string.IsNullOrWhiteSpace(answer);

            if (field.FieldType == 1 && !isEmpty)
            {
                try
                {
                    using JsonDocument document = JsonDocument.Parse(answer!);

                    isEmpty =
                        document.RootElement.ValueKind != JsonValueKind.Array ||
                        document.RootElement.GetArrayLength() == 0;
                }
                catch (JsonException)
                {
                    isEmpty = true;
                }
            }

            if (isEmpty)
            {
                ModelState.AddModelError(
                    string.Empty,
                    $"Заполни поле «{field.Name}».");
            }
        }
    }
    public List<string> GetSelectOptions(string? settings)
    {
        if (string.IsNullOrWhiteSpace(settings))
            return [];

        try
        {
            using JsonDocument document = JsonDocument.Parse(settings);

            if (!document.RootElement.TryGetProperty(
                    "options", out JsonElement options))
                return [];

            return options.EnumerateArray()
                .Where(x => x.ValueKind == JsonValueKind.String)
                .Select(x => x.GetString()!)
                .ToList();
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
