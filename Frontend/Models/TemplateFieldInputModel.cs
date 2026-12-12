using Frontend.Models.Api;

namespace Frontend.Models;

public class TemplateFieldInputModel
{
    public Guid? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public FieldType FieldType { get; set; }
    public bool IsRequired { get; set; }
    public int Order { get; set; }
    public string? Settings { get; set; }
}