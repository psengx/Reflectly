using System.Text.Json;

namespace ReflectlyWeb.DTO.Entry;

public class EntryToCreateDto
{
    public Guid TemplateId { get; set; }
    public Dictionary<Guid, JsonElement> Answers { get; set; }
}