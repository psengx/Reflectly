
using System.Text.Json;
using Frontend.Models.Api;
using Frontend.Services.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.Entries;

public class EditModel(EntryService entryService) : PageModel
{
    public EntryDto? Entry { get; set; }

    [BindProperty]
    public Dictionary<Guid, string> Answers { get; set; } = [];

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        Entry = await entryService.GetByIdAsync(id);

        if (Entry == null)
            return NotFound();

        InitializeAnswers();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        Entry = await entryService.GetByIdAsync(id);

        if (Entry == null)
            return NotFound();

        ValidateAnswers();

        if (!ModelState.IsValid)
            return Page();

        EntryDto? result = await entryService.UpdateAsync(
            id,
            ConvertAnswers());

        if (result == null)
            return NotFound();

        return RedirectToPage("/Entries/Details", new { id });
    }

    private void InitializeAnswers()
    {
        foreach (FieldSnapshotDto field in Entry!.Fields)
        {
            if (!Answers.ContainsKey(field.Id))
            {
                Answers[field.Id] = Entry.Answers[field.Id].ValueKind switch
                {
                    JsonValueKind.String => Entry.Answers[field.Id].GetString() ?? "",
                    JsonValueKind.Array => Entry.Answers[field.Id].GetRawText(),
                    JsonValueKind.Object => Entry.Answers[field.Id].GetRawText(),
                    JsonValueKind.True => "true",
                    JsonValueKind.False => "false",
                    JsonValueKind.Null => "",
                    _ => Entry.Answers[field.Id].GetRawText()
                };
            }
        }
    }
    private Dictionary<Guid, JsonElement> ConvertAnswers()
    {
        Dictionary<Guid, JsonElement> result = [];

        foreach (FieldSnapshotDto field in Entry!.Fields)
        {
            string? answer = Answers[field.Id];

            JsonElement value = field.FieldType switch
            {
                FieldType.Checklist => JsonDocument.Parse(
                    string.IsNullOrWhiteSpace(answer) ? "[]" : answer
                ).RootElement.Clone(),

                FieldType.Toggle => JsonSerializer.SerializeToElement(
                    bool.TryParse(answer, out bool toggle) && toggle
                ),

                _ => JsonSerializer.SerializeToElement(answer)
            };

            result[field.Id] = value;
        }

        return result;
    }
    private void ValidateAnswers()
    {
        foreach (FieldSnapshotDto field in Entry!.Fields)
        {
            if (!field.IsRequired)
                continue;

            Answers.TryGetValue(field.Id, out string? answer);

            bool isEmpty = string.IsNullOrWhiteSpace(answer);

            if (field.FieldType == FieldType.Checklist && !isEmpty)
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
