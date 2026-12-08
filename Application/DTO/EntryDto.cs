namespace Application.DTO;

public class EntryDto
{
    public string TemplateName { get; set; }
    public DateTime CreatedAt { get; set; }
    public Dictionary<string, string> Answers { get; set; }
    public Dictionary<Guid, string> Answers { get; set; }
}