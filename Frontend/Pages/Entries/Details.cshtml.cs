
using System.Text.Json;
using Frontend.Models.Api;
using Frontend.Services.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.Entries;

public class DetailsModel(EntryService entryService) : PageModel
{
    public EntryDto? Entry { get; set; }

    public Dictionary<Guid, string> Answers { get; set; } = [];
    private const string CheckedSymbol = "☑";
    private const string UncheckedSymbol = "☐";

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        Entry = await entryService.GetByIdAsync(id);

        if (Entry == null)
            return NotFound();

        Answers = Entry.Answers.ToDictionary(
            x => x.Key,
            x => x.Value.ValueKind switch
            {
                JsonValueKind.String => x.Value.GetString() ?? "",
                JsonValueKind.Array => x.Value.GetRawText(),
                JsonValueKind.Object => x.Value.GetRawText(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                JsonValueKind.Null => "",
                _ => x.Value.GetRawText()
            });
        
        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        EntryDto? entry = await entryService.GetByIdAsync(id);

        if (entry == null)
            return NotFound();

        bool deleted = await entryService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return RedirectToPage("/History/Index");
    }

    public async Task<IActionResult> OnGetExportAsync(Guid id)
    {
        FileExportDto? result =  await entryService.ExportAsync(id);
        if (result == null) return NotFound();
        
        return File(result.FileBytes, result.ContentType, result.FileName);
    }

    public string FormatAnswer(FieldSnapshotDto field)
    {
        if (!Answers.TryGetValue(field.Id, out string? answer) ||
            string.IsNullOrWhiteSpace(answer))
        {
            return "—";
        }

        return field.FieldType switch
        {
            // Text
            0 => answer,

            // Checklist
            1 => FormatChecklist(answer),

            // DateTime
            2 => FormatDateTime(answer),

            // Toggle
            3 => answer.ToLowerInvariant() == "true"
                ? "Да"
                : "Нет",

            // Select
            4 => answer,

            _ => answer
        };
    }

    private static string FormatChecklist(string answer)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(answer);

            if (document.RootElement.ValueKind != JsonValueKind.Array)
                return answer;

            List<string> items = [];

            foreach (JsonElement item in document.RootElement.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.String)
                {
                    items.Add($"☐ {item.GetString()}");
                    continue;
                }

                if (item.ValueKind != JsonValueKind.Object)
                    continue;

                string text = item.TryGetProperty("text", out var textElement)
                    ? textElement.GetString() ?? ""
                    : "";

                bool done = item.TryGetProperty("done", out var doneElement)
                            && doneElement.GetBoolean();

                string symbol = done ? CheckedSymbol : UncheckedSymbol;
                items.Add($"{symbol} {text}");
            }

            return items.Count == 0
                ? "—"
                : string.Join("\n", items);
        }
        catch (JsonException)
        {
            return answer;
        }
    }

    private static string FormatDateTime(string answer)
    {
        if (!DateTime.TryParse(answer, out DateTime date))
            return answer;

        return date.ToString("dd.MM.yyyy HH:mm");
    }
}
