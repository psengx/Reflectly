using System.Text.Json;
using Application.DTO;
using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behavior.Entries.Queries;

public class GetAllEntriesQuery : IRequest<List<EntryWithFieldNamesDto>>;

public class GetAllEntriesQueryHandler(IEntryRepository entryRepository) : IRequestHandler<GetAllEntriesQuery, List<EntryWithFieldNamesDto>>
{
    public async Task<List<EntryWithFieldNamesDto>> Handle(GetAllEntriesQuery request, CancellationToken cancellationToken)
    {
        List<EntryEntity> entries = await entryRepository.GetAllEntriesAsync();
        return entries.OrderBy(e => e.CreatedAt).Select(entry => entryRepository.TransformFieldIdsToNames(entry)).ToList();
    }
}