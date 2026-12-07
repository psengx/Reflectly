using System.Text.Json;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Behavior.Entries.Commands;

public class CreateEntryCommand : IRequest<EntryEntity>
{
    public Guid TemplateId { get; set; }
    public Dictionary<Guid, string> Answers { get; set; }
}

public class CreateEntryCommandHandler(
    ITemplateRepository templateRepository,
    IEntryRepository entryRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateEntryCommand, EntryEntity>
{
    public async Task<EntryEntity> Handle(CreateEntryCommand request, CancellationToken cancellationToken)
    {
        TemplateEntity? template = await templateRepository.GetTemplateByIdAsync(request.TemplateId);
        if (template == null)
            return null;

        EntryEntity entry = new()
        {
            Id = Guid.NewGuid(),
            Template = template,
            CreatedAt = DateTime.UtcNow,
            Answers = JsonSerializer.Serialize(request.Answers),
            FieldDefinitionSnapshot = JsonSerializer.Serialize(template.Fields)
        };
        
        await entryRepository.CreateEntryAsync(entry);
        await unitOfWork.SaveChangesAsync();
        
        return entry;
    }
}

public class CreateEntryCommandValidator : AbstractValidator<CreateEntryCommand>
{
    public CreateEntryCommandValidator()
    {
        RuleFor(x => x.TemplateId)
            .NotEmpty()
            .WithMessage("Не указан ID шаблона");

        RuleFor(x => x.Answers)
            .NotNull()
            .WithMessage("Не переданы ответы");
    }
}