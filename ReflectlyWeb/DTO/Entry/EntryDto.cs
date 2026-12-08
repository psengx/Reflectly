using Domain.Entities;

namespace ReflectlyWeb.DTO.Entry;

public class EntryDto
{
    public Guid Id { get; set; }
    public Guid TemplateId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Answers { get; set; }
    public string FieldDefinitionSnapshot { get; set; }
}