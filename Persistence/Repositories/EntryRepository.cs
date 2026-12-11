using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Application.DTO;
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
        return await context.Entries
            .Include(e => e.Template)
            .ToListAsync();
    }

    public async Task<EntryEntity?> GetEntryByIdAsync(Guid id)
    {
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
    public EntryDto TransformEntityToDto(EntryEntity entry)
    {
        Dictionary<Guid, JsonElement> answers = JsonSerializer.Deserialize<Dictionary<Guid, JsonElement>>(
            entry.Answers, JsonOptions()) ?? [];

        List<FieldSnapshotDto> fields = JsonSerializer.Deserialize<List<FieldSnapshotDto>>(
            entry.FieldDefinitionSnapshot, JsonOptions()) ?? [];

        return new EntryDto
        {
            Id = entry.Id,
            TemplateName = entry.Template.Name,
            CreatedAt = entry.CreatedAt,
            Fields = fields.OrderBy(f => f.Order).ToList(),
            Answers = answers
        };
    }
}