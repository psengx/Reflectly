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
    }

    public async Task<EntryEntity?> GetEntryByIdAsync(Guid id)
    {
        return await context.Entries.FirstOrDefaultAsync(e => e.Id == id);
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
}