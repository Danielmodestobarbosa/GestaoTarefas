using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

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
            .MaximumLength(150)
            .WithMessage("O título deve possuir no máximo 150 caracteres.");

        RuleFor(x => x.Descricao)
            .NotEmpty()
            .WithMessage("A descrição da tarefa é obrigatória.")
            .MaximumLength(1000)
            .WithMessage("A descrição deve possuir no máximo 1000 caracteres.");

        RuleFor(x => x.Prioridade)
            .IsInEnum()
            .WithMessage("A prioridade informada é inválida.");
    }
}

