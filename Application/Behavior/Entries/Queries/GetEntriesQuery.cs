using System.Text.Json;
using Application.DTO;
using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behavior.Entries.Queries;

public class GetAllEntriesQuery : IRequest<List<EntryDto>>
{
    public Guid? TemplateId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public bool SortDescending { get; set; } = true;
}

public class GetAllEntriesQueryHandler(IEntryRepository entryRepository) : IRequestHandler<GetAllEntriesQuery, List<EntryDto>>
{
    public async Task<List<EntryDto>> Handle(GetAllEntriesQuery request, CancellationToken cancellationToken)
    {
        List<EntryEntity> entries = await entryRepository.GetAllEntriesAsync();
        IQueryable<EntryEntity> query = entries.AsQueryable();
        if (request.From.HasValue)
            query = query.Where(e => e.CreatedAt >= request.From);
        if (request.To.HasValue)
            query = query.Where(e => e.CreatedAt <= request.To);
        if (request.TemplateId.HasValue)
            query = query.Where(e => e.TemplateId == request.TemplateId);
        query = request.SortDescending
            ? query.OrderByDescending(x => x.CreatedAt)
            : query.OrderBy(x => x.CreatedAt);
        
        return query.Select(entry => entryRepository.TransformEntityToDto(entry)).ToList();
    }
}