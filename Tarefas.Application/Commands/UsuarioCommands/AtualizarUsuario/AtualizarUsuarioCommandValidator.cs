using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tarefas.Application.Commands.UsuarioCommands.AtualizarUsuario;

public sealed class AtualizarUsuarioCommandValidator
    : AbstractValidator<AtualizarUsuarioCommand>
{
    public AtualizarUsuarioCommandValidator()
    {
        RuleFor(x => x.UsuarioId)
            .NotEmpty()
            .WithMessage("O identificador do usuário é obrigatório.");

        RuleFor(x => x.Nome)
            .NotNull()
            .WithMessage("O nome do usuário é obrigatório.");

        RuleFor(x => x.Email)
            .NotNull()
            .WithMessage("O e-mail do usuário é obrigatório.");
    }
}

