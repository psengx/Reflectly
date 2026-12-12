using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Frontend.Models.Api;

namespace Frontend.Services.Api;

public class EntryService(IHttpClientFactory httpClientFactory)
{
    private readonly HttpClient _httpClient =
        httpClientFactory.CreateClient("ReflectlyApi");

    public async Task<List<EntryDto>> GetAllAsync(
        EntryFiltersDto? filters = null)
    {
        string url = GetOrExportUrlBuilder(filters, false);

        return await _httpClient.GetFromJsonAsync<List<EntryDto>>(url)
               ?? [];
    }

    public async Task<EntryDto?> GetByIdAsync(Guid id)
    {
        var response = await _httpClient.GetAsync($"api/Entry/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<EntryDto>();
    }

    public async Task<EntryDto> CreateAsync(EntryToCreateDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/Entry", dto);

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<EntryDto>())!;
    }

    public async Task<EntryDto?> UpdateAsync(
        Guid id,
        Dictionary<Guid, JsonElement> answers)
    {
        var response = await _httpClient.PutAsJsonAsync(
            $"api/Entry/{id}",
            answers);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<EntryDto>();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"api/Entry/{id}");

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<bool>();
    }
    
    public async Task<FileExportDto?> ExportAsync(Guid id)
    {
        var response = await _httpClient.GetAsync($"api/Entry/{id}/export");
        
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsByteArrayAsync();

        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar;

        return new(content, fileName);
    }
    public async Task<FileExportDto?> ExportAsync(EntryFiltersDto? filters)
    {
        string url = GetOrExportUrlBuilder(filters, true);
        var response = await _httpClient.GetAsync(url);
        
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsByteArrayAsync();

        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar;

        return new(content, fileName);
    }

    public string GetOrExportUrlBuilder(EntryFiltersDto? filters, bool isExport)
    {
        filters ??= new EntryFiltersDto();
        List<string> query = [];

        if (filters.TemplateId.HasValue)
            query.Add($"TemplateId={filters.TemplateId}");

        if (filters.From.HasValue)
            query.Add($"From={Uri.EscapeDataString(filters.From.Value.ToString("O", CultureInfo.InvariantCulture))}");

        if (filters.To.HasValue)
            query.Add($"To={Uri.EscapeDataString(filters.To.Value.ToString("O", CultureInfo.InvariantCulture))}");

        query.Add($"SortDescending={filters.SortDescending.ToString().ToLowerInvariant()}");

        string url = !isExport  ? "api/Entry?" : "api/Entry/export?";
        url += string.Join("&", query);
        return url;
    }
}