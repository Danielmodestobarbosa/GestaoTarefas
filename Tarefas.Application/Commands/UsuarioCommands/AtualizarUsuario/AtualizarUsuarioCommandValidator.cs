
using FluentValidation;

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
            .Must(nome => !string.IsNullOrWhiteSpace(nome?.Trim()))
            .WithMessage("O nome do usuário é obrigatório.")
            .MinimumLength(3)
            .WithMessage("O nome do usuário deve possuir no mínimo 3 caracteres.")
            .MaximumLength(100)
            .WithMessage("O nome do usuário deve possuir no máximo 100 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("O e-mail do usuário é obrigatório.")
            .EmailAddress()
            .WithMessage("O e-mail informado é inválido.")
            .MaximumLength(254)
            .WithMessage("O e-mail deve possuir no máximo 254 caracteres.");
    }
}
