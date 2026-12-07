using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Behavior.Entries.Commands;

public class DeleteEntryCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}

public class DeleteEntryCommandHandler(
    IEntryRepository entryRepository) : IRequestHandler<DeleteEntryCommand, bool>
{
    public async Task<bool> Handle(DeleteEntryCommand request, CancellationToken cancellationToken)
    {
        EntryEntity? entity = await entryRepository.GetEntryByIdAsync(request.Id);
        if (entity == null)
            return false;
        
        return await entryRepository.DeleteEntryAsync(entity);
    }
}
public class DeleteEntryCommandValidator : AbstractValidator<DeleteEntryCommand>
{
    public DeleteEntryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Не указан ID записи");
    }
}