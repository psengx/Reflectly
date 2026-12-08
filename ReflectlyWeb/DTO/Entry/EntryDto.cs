using Domain.Entities;

namespace ReflectlyWeb.DTO.Entry;

public class EntryDto
{
    public string TemplateName { get; set; }
    public Dictionary<string, string> Answers { get; set; }
}