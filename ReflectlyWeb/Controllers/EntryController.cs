using System.Text.Json;
using Application.Behavior.Entries.Commands;
using Application.Behavior.Entries.Queries;
using Application.DTO;
using Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ReflectlyWeb.DTO.Entry;

namespace ReflectlyWeb.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EntryController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<EntryDto> CreateEntry([FromBody] EntryToCreateDto dto)
    {
        CreateEntryCommand command = new()
        {
            Answers = dto.Answers,
            TemplateId = dto.TemplateId,
        };
        
        EntryDto result = await mediator.Send(command);
        
        return result.Adapt<EntryDto>();
    }

    [HttpGet]
    public async Task<List<EntryDto>> GetAllEntries([FromQuery] EntryFiltersDto filters)
    {
        GetAllEntriesQuery query = new()
        {
            From =  filters.From, 
            To = filters.To, 
            TemplateId = filters.TemplateId, 
            SortDescending = filters.SortDescending
        };
        List<EntryDto> result = await mediator.Send(query);
        return result.Adapt<List<EntryDto>>();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EntryDto>> GetEntryById([FromRoute] Guid id)
    {
        GetEntryByIdQuery query = new() { Id = id };
        EntryDto? result = await mediator.Send(query);
        return result == null ? NotFound() : result.Adapt<EntryDto>();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<EntryDto>> UpdateEntry([FromRoute] Guid id, [FromBody] Dictionary<Guid, JsonElement> answers)
    {
        UpdateEntryCommand command = new()
        {
            Id = id,
            Answers = answers,
        };
        EntryDto? result = await mediator.Send(command);
        return result == null ? NotFound() : result.Adapt<EntryDto>();
    }

    [HttpDelete("{id}")]
    public async Task<bool> DeleteEntry([FromRoute] Guid id)
    {
        DeleteEntryCommand command = new() { Id = id };
        bool result = await mediator.Send(command);
        return result;
    }
}