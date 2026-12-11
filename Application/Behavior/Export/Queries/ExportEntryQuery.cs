using System.Text;
using Application.DTO;
using Application.Interfaces.Repositories;
using Application.Services;
using Domain.Entities;
using MediatR;

namespace Application.Behavior.Export.Queries;

public class ExportEntryQuery : IRequest<FileExportDto?>
{
    public Guid Id { get; set; }
}

public class ExportEntryQueryHandler(
    MarkdownExportService exportService,
    IEntryRepository entryRepository) : IRequestHandler<ExportEntryQuery, FileExportDto?>
{
    public async Task<FileExportDto?> Handle(ExportEntryQuery request, CancellationToken cancellationToken)
    {
        EntryEntity? entry = await entryRepository.GetEntryByIdAsync(request.Id);
        if (entry == null)
            return null;
        
        string mdEntry = exportService.ConvertEntryToMarkdown(entry);
        byte[] fileBytes = Encoding.UTF8.GetBytes(mdEntry);
        string fileName = $"{entry.Template.Name}-от-{entry.CreatedAt.ToString("d")}.md";
        return new FileExportDto(fileBytes, fileName);
    }
}