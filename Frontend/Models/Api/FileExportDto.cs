namespace Frontend.Models.Api;

public class FileExportDto (byte[] fileBytes, string fileName)
{
    public byte[] FileBytes { get; set; } = fileBytes;
    public string ContentType { get; set; } = "text/markdown; charset=utf-8";
    public string FileName { get; set; } = fileName;
}