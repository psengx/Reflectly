using System.Text.Json;

namespace Application.DTO;

public class EntryExportDto
{
    public string CreatedAt { get; set; }
    public string TemplateName { get; set; }
    public List<FieldSnapshotDto> Fields { get; set; } = [];
    public Dictionary<Guid, JsonElement> Answers { get; set; } = [];
}