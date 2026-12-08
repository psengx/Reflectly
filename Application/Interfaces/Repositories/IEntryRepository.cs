using System.Text.Json;
using Application.DTO;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IEntryRepository
{
    Task<EntryEntity> CreateEntryAsync(EntryEntity entry);
    Task<List<EntryEntity>> GetAllEntriesAsync();
    Task<EntryEntity?> GetEntryByIdAsync(Guid id);
    Task<bool> DeleteEntryAsync(EntryEntity entry);
    EntryWithFieldNamesDto TransformFieldIdsToNames(EntryEntity entry);
    JsonSerializerOptions JsonOptions();
}