using System.Text;
using Application.Behavior.Entries.Queries;
using Application.DTO;
using Application.Interfaces.Repositories;
using Application.Services;
using Domain.Entities;
using MediatR;

namespace Application.Behavior.Export.Queries;

public class ExportEntriesQuery : IRequest<FileExportDto?>
{
    public EntryFiltersDto? Filters { get; set; }
}

public class ExportEntriesQueryHandler(IEntryRepository entryRepository, 
    MarkdownExportService exportService) 
    : IRequestHandler<ExportEntriesQuery, FileExportDto?>
{
    public async Task<FileExportDto?> Handle(ExportEntriesQuery request, CancellationToken cancellationToken)
    {
        List<EntryEntity> entries = request.Filters == null ? 
            await entryRepository.GetEntriesAsync() : 
            await entryRepository.GetEntriesAsync(request.Filters);
        
        string? templateName = (request.Filters.TemplateId.HasValue) ? entries.First().Template.Name : null;
        
        string mdEntries = exportService.ConvertEntriesToMarkdown(entries, request.Filters, templateName);
        byte[] fileBytes = Encoding.UTF8.GetBytes(mdEntries);
        string fileName = exportService.GenerateFileName(request.Filters, templateName);
        return new FileExportDto(fileBytes, fileName);
    }
}