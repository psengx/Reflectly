using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories;

public class EntryRepository(ApplicationContext context) : IEntryRepository
{
    public async Task<EntryEntity> CreateEntryAsync(EntryEntity entry)
    {
        await context.Entries.AddAsync(entry);
        return entry;
    }

    public async Task<List<EntryEntity>> GetAllEntriesAsync()
    {
        return await context.Entries.ToListAsync();
        return await context.Entries
            .Include(e => e.Template)
            .ToListAsync();
    }

    public async Task<EntryEntity?> GetEntryByIdAsync(Guid id)
    {
        return await context.Entries.FirstOrDefaultAsync(e => e.Id == id);
        return await context.Entries
            .Include(e => e.Template)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<bool> DeleteEntryAsync(EntryEntity entry)
    {
        context.Entries.Remove(entry);
        return await context.SaveChangesAsync() > 0;
    }

    public JsonSerializerOptions JsonOptions()
    {
        return new()
        {
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
        };
    }
    public EntryWithFieldNamesDto TransformFieldIdsToNames(EntryEntity entry)
    {
        Dictionary<Guid, string> answers = JsonSerializer.Deserialize<Dictionary<Guid, string>>(
            entry.Answers, JsonOptions()) ?? new();

        List<FieldSnapshotDto> fields = JsonSerializer.Deserialize<List<FieldSnapshotDto>>(
            entry.FieldDefinitionSnapshot, JsonOptions()) ?? new();

        Dictionary<Guid, string> fieldsById = fields.ToDictionary(
            field => field.Id,
            field => field.Name
        );
        Dictionary<string, string> answersByName = answers
            .Where(answer => fieldsById.ContainsKey(answer.Key))
            .ToDictionary(
                answer => fieldsById[answer.Key],
                answer => answer.Value
            );
        return new EntryWithFieldNamesDto()
        {
            TemplateName = entry.Template.Name,
            Answers = answersByName
        };
    }
}