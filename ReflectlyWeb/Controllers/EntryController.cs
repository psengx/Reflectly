using Application.Behavior.Entries.Commands;
using Application.Behavior.Entries.Queries;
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
        
        EntryEntity result = await mediator.Send(command);
        
        return result.Adapt<EntryDto>();
    }

    [HttpGet]
    public async Task<List<EntryDto>> GetAllEntries()
    {
        GetAllEntriesQuery query = new();
        List<EntryEntity> result = await mediator.Send(query);
        return result.Adapt<List<EntryDto>>();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EntryDto>> GetEntryById([FromRoute] Guid id)
    {
        GetEntryByIdQuery query = new() { Id = id };
        EntryEntity? result = await mediator.Send(query);
        return result == null ? NotFound() : result.Adapt<EntryDto>();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<EntryDto>> UpdateEntry([FromRoute] Guid id, [FromBody] Dictionary<Guid, string> answers)
    {
        UpdateEntryCommand command = new()
        {
            Id = id,
            Answers = answers,
        };
        EntryEntity? result = await mediator.Send(command);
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