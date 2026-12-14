using System.Text.Json;

namespace Frontend.Models.Api;

public class EntryDto
{
    public Guid Id { get; set; }
    public string TemplateName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<FieldSnapshotDto> Fields { get; set; } = [];
    public Dictionary<Guid, JsonElement> Answers { get; set; } = [];
}

public class EntryToCreateDto
{
    public Guid TemplateId { get; set; }
    public Dictionary<Guid, JsonElement> Answers { get; set; } = [];
}

public class EntryFiltersDto
{
    public Guid? TemplateId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public bool SortDescending { get; set; } = true;
}