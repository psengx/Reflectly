using System.Text;
using System.Text.Json;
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

    public string ConvertEntriesToMarkdown(IEnumerable<EntryEntity> entities)
    {
        StringBuilder sb = new();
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
            CreatedAt = entity.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
            Fields = JsonSerializer.Deserialize<List<FieldSnapshotDto>>(entity.FieldDefinitionSnapshot, entryRepository.JsonOptions()) ?? [],
            TemplateName = entity.Template.Name
        };
        return exportDto;
    }
}
public record ChecklistItemDto(bool done, string text);