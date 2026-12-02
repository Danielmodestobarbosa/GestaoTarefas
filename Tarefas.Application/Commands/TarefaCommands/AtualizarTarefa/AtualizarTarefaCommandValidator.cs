using FluentValidation;

namespace Tarefas.Application.Commands.TarefaCommands.AtualizarTarefa;

public sealed class AtualizarTarefaCommandValidator 
    : AbstractValidator<AtualizarTarefaCommand>
{
    public AtualizarTarefaCommandValidator()
    {
        RuleFor(x => x.TarefaId)
            .NotEmpty()
            .WithMessage("O identificador da tarefa é obrigatório.");

        RuleFor(x => x.Titulo)
            .NotEmpty()
            .WithMessage("O título da tarefa é obrigatório.")
            .MaximumLength(100)
            .WithMessage("O título deve possuir no máximo 100 caracteres.");

        RuleFor(x => x.Descricao)
            .MaximumLength(1000)
            .WithMessage("A descrição deve possuir no máximo 1000 caracteres.");

        RuleFor(x => x.Prioridade)
            .IsInEnum()
            .WithMessage("A prioridade informada é inválida.");
    }
}

