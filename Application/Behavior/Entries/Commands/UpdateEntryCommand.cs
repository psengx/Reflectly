using System.Text.Json;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Behavior.Entries.Commands;

public class UpdateEntryCommand : IRequest<EntryEntity?>
{
    public Guid Id { get; set; }
    public Dictionary<Guid, string> Answers { get; set; }
}

public class UpdateEntryCommandHandler(
    IEntryRepository entryRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateEntryCommand, EntryEntity?>
{
    public async Task<EntryEntity?> Handle(UpdateEntryCommand request, CancellationToken cancellationToken)
    {
        EntryEntity? entry = await entryRepository.GetEntryByIdAsync(request.Id);
        if (entry == null)
            return null;
        
        List<TemplateFieldEntity> fields = JsonSerializer.Deserialize<List<TemplateFieldEntity>>(entry.FieldDefinitionSnapshot);

        HashSet<Guid> fieldIds = fields.Select(f => f.Id).ToHashSet();

        if (request.Answers.Keys.Any(id => !fieldIds.Contains(id)))
            throw new ArgumentException("Неизвестное поле");

        entry.Answers = JsonSerializer.Serialize(request.Answers);

        await unitOfWork.SaveChangesAsync();
        return entry;
    }
}

public class UpdateEntryCommandValidator : AbstractValidator<UpdateEntryCommand>
{
    public UpdateEntryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Не указан ID записи");

        RuleFor(x => x.Answers)
            .NotNull()
            .WithMessage("Не переданы ответы");
    }
}