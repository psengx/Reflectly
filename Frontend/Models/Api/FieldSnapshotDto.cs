namespace Frontend.Models.Api;

public class FieldSnapshotDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public FieldType FieldType { get; set; }
    public bool IsRequired { get; set; }
    public int Order { get; set; }
    public string? Settings { get; set; }
}

public enum FieldType
{
    Text,
    Checklist,
    DateTime,
    Toggle,
    Select
}