namespace Application.DTO;

public class EntryWithFieldNamesDto
{
    public string TemplateName { get; set; }
    public Dictionary<string, string> Answers { get; set; }
}