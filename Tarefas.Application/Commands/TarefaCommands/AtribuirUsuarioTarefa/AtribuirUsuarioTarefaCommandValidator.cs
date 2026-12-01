using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tarefas.Application.Commands.TarefaCommands.AtribuirUsuarioTarefa;

public sealed class AtribuirUsuarioTarefaCommandValidator
    : AbstractValidator<AtribuirUsuarioTarefaCommand>
{
    public AtribuirUsuarioTarefaCommandValidator()
    {
        RuleFor(x => x.TarefaId)
            .NotEmpty()
            .WithMessage("O identificador da tarefa é obrigatório.");

        RuleFor(x => x.UsuarioId)
            .NotEmpty()
            .WithMessage("O identificador do usuário é obrigatório.");
    }
}


