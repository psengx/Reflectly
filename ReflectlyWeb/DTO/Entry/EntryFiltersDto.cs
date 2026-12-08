namespace ReflectlyWeb.DTO.Entry;

public class EntryFiltersDto
{
    public Guid? TemplateId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public bool SortDescending { get; set; } = true;
}