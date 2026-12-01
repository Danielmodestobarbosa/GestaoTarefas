using FluentValidation;

namespace Tarefas.Application.Commands.UsuarioCommands.AtivarUsuario;

public sealed class AtivarUsuarioCommandValidator 
    : AbstractValidator<AtivarUsuarioCommand>
{
    public AtivarUsuarioCommandValidator()
    {
        RuleFor(x => x.UsuarioId)
            .NotEmpty()
            .WithMessage("O identificado do usuário é obrigatório");
    }
}

