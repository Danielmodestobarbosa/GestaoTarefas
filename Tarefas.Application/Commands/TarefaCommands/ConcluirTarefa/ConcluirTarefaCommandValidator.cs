using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tarefas.Application.Commands.TarefaCommands.ConcluirTarefa;

public sealed class ConcluirTarefaCommandValidator
    : AbstractValidator<ConcluirTarefaCommand>
{
    public ConcluirTarefaCommandValidator()
    {
        RuleFor(x => x.TarefaId)
            .NotEmpty()
            .WithMessage("O identificador da tarefa é obrigatório.");
    }
}

