using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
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
        List<TemplateFieldEntity> fields = JsonSerializer.Deserialize<List<TemplateFieldEntity>>(
            entry.FieldDefinitionSnapshot, entryRepository.JsonOptions());

        HashSet<Guid> fieldIds = fields.Select(f => f.Id).ToHashSet();

        HashSet<Guid> unknownFieldIds = request.Answers.Keys
            .Where(id => !fieldIds.Contains(id))
            .ToHashSet();

        if (unknownFieldIds.Any())
            throw new ArgumentException($"Неизвестные поля: {string.Join(", ", unknownFieldIds)}");

        entry.Answers = JsonSerializer.Serialize(request.Answers, entryRepository.JsonOptions());

        await unitOfWork.SaveChangesAsync();
        return entry;
    }
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
    };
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