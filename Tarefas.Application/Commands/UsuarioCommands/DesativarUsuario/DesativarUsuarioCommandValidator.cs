using FluentValidation;

namespace Tarefas.Application.Commands.UsuarioCommands.DesativarUsuario;

public sealed class DesativarUsuarioCommandValidator
    : AbstractValidator<DesativarUsuarioCommand>
{
    public DesativarUsuarioCommandValidator()
    {
        RuleFor(x => x.UsuarioId)
            .NotEmpty()
            .WithMessage("O identificado do usuário é obrigatório");
    }
}

