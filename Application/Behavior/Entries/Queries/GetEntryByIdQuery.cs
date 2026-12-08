using System.Text.Json;
using Application.DTO;
using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behavior.Entries.Queries;

public class GetEntryByIdQuery : IRequest<EntryDto?>
{
    public Guid Id { get; set; }
}

public class GetEntryByIdQueryHandler(IEntryRepository entryRepository)
    : IRequestHandler<GetEntryByIdQuery, EntryDto?>
{
    public async Task<EntryDto?> Handle(GetEntryByIdQuery query, CancellationToken cancellationToken)
    {
        EntryEntity? entry = await entryRepository.GetEntryByIdAsync(query.Id);
        if (entry is null)
            return null;

        return entryRepository.TransformEntityToDto(entry);
    }
}