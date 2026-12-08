namespace ReflectlyWeb.DTO.Entry;

public class EntryToCreateDto
{
    public Guid TemplateId { get; set; }
    public Dictionary<Guid, string> Answers { get; set; }
}