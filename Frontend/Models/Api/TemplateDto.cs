namespace Frontend.Models.Api;

public class TemplateDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsArchived { get; set; }
    public List<TemplateFieldDto> Fields { get; set; } = [];
}

public class TemplateFieldDto
{
    public Guid? Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Числовое значение Domain.Models.FieldType
    public int FieldType { get; set; }

    public bool IsRequired { get; set; }
    public int Order { get; set; }
    public string? Settings { get; set; }
}

public class TemplateToCreateOrUpdateDto
{
    public string Name { get; set; } = string.Empty;
    public List<TemplateFieldDto> Fields { get; set; } = [];
}