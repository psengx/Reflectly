using System.Text;
using System.Text.Json;
using Application.DTO;
using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behavior.Entries.Queries;

public class GetEntriesQuery : IRequest<List<EntryDto>>
{
    public EntryFiltersDto? Filters;
}

public class GetEntriesQueryHandler(IEntryRepository entryRepository) : IRequestHandler<GetEntriesQuery, List<EntryDto>>
{
    public async Task<List<EntryDto>> Handle(GetEntriesQuery request, CancellationToken cancellationToken)
    {
        List<EntryEntity> entries = await entryRepository.GetEntriesAsync();
        if (request.Filters == null)
            return entries.Select(entry => entryRepository.TransformEntityToDto(entry)).ToList();;

        entries = await entryRepository.GetEntriesAsync(request.Filters);
        return entries.Select(entry => entryRepository.TransformEntityToDto(entry)).ToList();
    }
}