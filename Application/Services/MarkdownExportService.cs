using System.Text;
using System.Text.Json;
using Application.Behavior.Export.Queries;
using Application.DTO;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Models;

namespace Application.Services;

public class MarkdownExportService(IEntryRepository entryRepository)
{
    public string ConvertEntryToMarkdown(EntryEntity entity)
    {
        EntryExportDto exportDto = MapToExportDto(entity);
        StringBuilder sb = new();

        sb.AppendLine($" ## {exportDto.TemplateName}");
        sb.AppendLine("");
        
        sb.AppendLine($" > {exportDto.CreatedAt}");
        sb.AppendLine("");

        foreach (KeyValuePair<Guid, JsonElement> answer in exportDto.Answers)
        {
            FieldSnapshotDto field = exportDto.Fields.First(f => f.Id == answer.Key);
            sb.AppendLine($" #### {field.Name}");
            sb.AppendLine("");
            switch (field.FieldType)
            {
                case FieldType.Checklist:
                    List<ChecklistItemDto> items = answer.Value.Deserialize<List<ChecklistItemDto>>(entryRepository.JsonOptions()) ?? [];
                    foreach (ChecklistItemDto item in items)
                    {
                        string checkbox = item.done ? " [x] " : " [ ] ";
                        sb.AppendLine($"- {checkbox} {item.text}");
                    }
                    sb.AppendLine(""); 
                break;
                case FieldType.Toggle:
                    sb.AppendLine(Convert.ToBoolean(answer.Value.ToString()) ? "- [x] Да " : "- [ ] Нет ");
                    sb.AppendLine(""); 
                break;
                case FieldType.DateTime:
                    sb.AppendLine(answer.Value.GetDateTime().ToString("yyyy-MM-dd HH:mm"));
                    sb.AppendLine("");
                break;
                default:
                    sb.AppendLine(answer.Value.ToString());
                    sb.AppendLine("");
                break;
            }
        }
        return sb.ToString();
    }

    public string ConvertEntriesToMarkdown(IEnumerable<EntryEntity> entities, EntryFiltersDto? filters, string? templateName = null)
    {
        StringBuilder sb = new();
        sb.AppendLine($" # {GenerateFileName(filters, templateName)[..^3]}\n");
        foreach (EntryEntity entity in entities)
        {
            sb.AppendLine("---\n");
            sb.AppendLine(ConvertEntryToMarkdown(entity));
            sb.AppendLine("");
        }
        return sb.ToString();
    }

    public EntryExportDto MapToExportDto(EntryEntity entity)
    {
        EntryExportDto exportDto = new()
        {
            Answers = JsonSerializer.Deserialize<Dictionary<Guid, JsonElement>>(entity.Answers, entryRepository.JsonOptions()) ?? [],
            CreatedAt = entity.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
            Fields = JsonSerializer.Deserialize<List<FieldSnapshotDto>>(entity.FieldDefinitionSnapshot, entryRepository.JsonOptions()) ?? [],
            TemplateName = entity.Template.Name
        };
        return exportDto;
    }

    public string GenerateFileName(EntryFiltersDto? filters, string? templateName = null)
    {
        if (filters == null) return "Все записи.md";
        StringBuilder sb = new();
        
        sb.Append("Записи");
        
        if (filters.TemplateId.HasValue)
            sb.Append($" «{templateName}»");

        if (filters.From.HasValue && filters.To.HasValue && filters.From.Value == filters.To.Value)
        {
            sb.Append($" от {filters.From.Value}.md");
            return sb.ToString();
        }
        
        if (filters.From.HasValue)
            sb.Append($" после {filters.From.Value}");
        if (filters.To.HasValue)
            sb.Append($" до {filters.To.Value}");
        
        sb.Append(".md");
        return sb.ToString();
    }
}
public record ChecklistItemDto(bool done, string text);