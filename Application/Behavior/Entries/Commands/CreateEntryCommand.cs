using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Application.DTO;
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
            Answers = JsonSerializer.Serialize(request.Answers, entryRepository.JsonOptions()),
            FieldDefinitionSnapshot = MakeFieldDefinitionSnapshot(template)
        };
        
        await entryRepository.CreateEntryAsync(entry);
        await unitOfWork.SaveChangesAsync();
        
        return entry;
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
    };

    public static string MakeFieldDefinitionSnapshot(TemplateEntity template)
    {
        var fields = template.Fields.Select(field => new FieldSnapshotDto
        {
            Id = field.Id,
            Name = field.Name,
            FieldType = field.FieldType,
            IsRequired = field.IsRequired,
            Order = field.Order
        }).ToList();

        return JsonSerializer.Serialize(fields, JsonOptions);
        
        return JsonSerializer.Serialize(fields, entryRepository.JsonOptions());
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