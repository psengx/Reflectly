using System.Net;
using System.Net.Http.Json;
using Frontend.Models.Api;

namespace Frontend.Services.Api;

public class TemplateService(IHttpClientFactory httpClientFactory)
{
    private readonly HttpClient _httpClient =
        httpClientFactory.CreateClient("ReflectlyApi");

    public async Task<List<TemplateDto>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<TemplateDto>>(
            "api/Template") ?? [];
    }

    public async Task<TemplateDto?> GetByIdAsync(Guid id)
    {
        var response = await _httpClient.GetAsync($"api/Template/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TemplateDto>();
    }

    public async Task<TemplateDto> CreateAsync(
        TemplateToCreateOrUpdateDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/Template",
            dto);

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<TemplateDto>())!;
    }

    public async Task<TemplateDto?> UpdateAsync(
        Guid id,
        TemplateToCreateOrUpdateDto dto)
    {
        var response = await _httpClient.PutAsJsonAsync(
            $"api/Template/{id}/update",
            dto);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TemplateDto>();
    }

    public async Task<bool> ArchiveAsync(Guid id)
    {
        var response = await _httpClient.PutAsync(
            $"api/Template/{id}/archive",
            null);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return false;

        response.EnsureSuccessStatusCode();

        return true;
    }
    public async Task<bool> UnarchiveAsync(Guid id)
    {
        var response = await _httpClient.PutAsync(
            $"api/Template/{id}/unarchive",
            null);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return false;

        response.EnsureSuccessStatusCode();

        return true;
    }
}