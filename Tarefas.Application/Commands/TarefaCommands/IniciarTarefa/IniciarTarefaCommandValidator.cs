using FluentValidation;


namespace Tarefas.Application.Commands.TarefaCommands.IniciarTarefa;

public sealed class IniciarTarefaCommandValidator
    : AbstractValidator<IniciarTarefaCommand>
{
    public IniciarTarefaCommandValidator()
    {
        RuleFor(x => x.TarefaId)
            .NotEmpty()
            .WithMessage("O identificador da tarefa é obrigatório.");
    }   
}

