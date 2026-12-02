

using FluentValidation;

namespace Tarefas.Application.Commands.UsuarioCommands.AutenticarUsuario;

public sealed class AutenticarUsuarioCommandValidator
    : AbstractValidator<AutenticarUsuarioCommand>
{
    public AutenticarUsuarioCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("O e-mail é obrigatório.")
            .EmailAddress()
            .WithMessage("O e-mail informado é inválido.")
            .MaximumLength(254)
            .WithMessage("O e-mail deve possuir no máximo 254 caracteres.");

        RuleFor(x => x.Senha)
            .NotEmpty()
            .WithMessage("A senha é obrigatória.")
            .Must(senha => !string.IsNullOrWhiteSpace(senha))
            .WithMessage("A senha não pode conter apenas espaços.");
    }
}
