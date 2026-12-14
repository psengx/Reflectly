namespace Application.DTO;
public class EntryFiltersDto
{
    public Guid? TemplateId { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public bool SortDescending { get; set; } = true;
}