using Application.Behavior.Templates.Queries;
using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behavior.Entries.Queries;

public class GetAllEntriesQuery : IRequest<List<EntryEntity>>;

public class GetAllEntriesQueryHandler(IEntryRepository entryRepository) : IRequestHandler<GetAllEntriesQuery, List<EntryEntity>>
{
    public async Task<List<EntryEntity>> Handle(GetAllEntriesQuery request, CancellationToken cancellationToken)
    {
        return await entryRepository.GetAllEntriesAsync();
    }
}