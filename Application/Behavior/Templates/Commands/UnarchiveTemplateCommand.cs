using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Behavior.Templates.Commands;

public class UnarchiveTemplateCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}

public class UnarchiveTemplateCommandHandler(
    ITemplateRepository templateRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<UnarchiveTemplateCommand, bool>
{
    public async Task<bool> Handle(UnarchiveTemplateCommand request, CancellationToken cancellationToken)
    {
        TemplateEntity? template = await templateRepository.GetTemplateByIdAsync(request.Id);
        if (template == null)
            return false;

        template.IsArchived = false;
        await unitOfWork.SaveChangesAsync();
        return true;
    }
}

public class UnarchiveTemplateCommandValidator
    : AbstractValidator<ArchiveTemplateCommand>
{
    public UnarchiveTemplateCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Не указан идентификатор шаблона.");
    }
}