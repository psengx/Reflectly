using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behavior.Entries.Queries;

public class GetEntryByIdQuery : IRequest<EntryEntity?>
{
    public Guid Id { get; set; }
}

public class GetEntryByIdQueryHandler(IEntryRepository entryRepository)
    : IRequestHandler<GetEntryByIdQuery, EntryEntity?>
{
    public async Task<EntryEntity?> Handle(GetEntryByIdQuery query, CancellationToken cancellationToken)
    {
        return await entryRepository.GetEntryByIdAsync(query.Id);
    }
}