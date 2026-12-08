namespace Application.DTO;

public class EntryDto
{
    public Guid Id { get; set; }
    public string TemplateName { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<FieldSnapshotDto> Fields { get; set; } = [];
    public Dictionary<Guid, string> Answers { get; set; } = [];
}