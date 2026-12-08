using System.Text.Json;
using Application.DTO;
using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behavior.Entries.Queries;

public class GetEntryByIdQuery : IRequest<EntryWithFieldNamesDto?>
{
    public Guid Id { get; set; }
}

public class GetEntryByIdQueryHandler(IEntryRepository entryRepository)
    : IRequestHandler<GetEntryByIdQuery, EntryWithFieldNamesDto?>
{
    public async Task<EntryWithFieldNamesDto?> Handle(GetEntryByIdQuery query, CancellationToken cancellationToken)
    {
        EntryEntity? entry = await entryRepository.GetEntryByIdAsync(query.Id);
        if (entry is null)
            return null;

        return entryRepository.TransformFieldIdsToNames(entry);
    }
}