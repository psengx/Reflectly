using System.Text.Json;
using Application.DTO;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IEntryRepository
{
    Task<EntryEntity> CreateEntryAsync(EntryEntity entry);
    Task<List<EntryEntity>> GetEntriesAsync();
    Task<List<EntryEntity>> GetEntriesAsync(EntryFiltersDto filters);
    Task<EntryEntity?> GetEntryByIdAsync(Guid id);
    Task<bool> DeleteEntryAsync(EntryEntity entry);
    EntryDto TransformEntityToDto(EntryEntity entry);
    JsonSerializerOptions JsonOptions();
}