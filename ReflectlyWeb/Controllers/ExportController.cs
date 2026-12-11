using Application.Behavior.Export.Queries;
using Application.DTO;
using Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ReflectlyWeb.DTO.Entry;

namespace ReflectlyWeb.Controllers;

[ApiController]
[Route("api/Entry")]
public class ExportController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id}/export")]
    public async Task<IActionResult> ExportEntry([FromRoute] Guid id)
    {
        ExportEntryQuery query = new() { Id = id };
        FileExportDto? result = await  mediator.Send(query);
        if (result == null)
            return BadRequest();
        return File(result.FileBytes,  result.ContentType, result.FileName);
    }
    [HttpGet("export")]
    public async Task<IActionResult> ExportEntries([FromQuery] EntryFiltersDto filters)
    {
        ExportEntriesQuery query = new() { Filters = filters };
        FileExportDto? result = await  mediator.Send(query);
        if (result == null)
            return BadRequest();
        return File(result.FileBytes,  result.ContentType, result.FileName);
    }
}