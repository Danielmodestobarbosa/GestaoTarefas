
using FluentValidation;

namespace Tarefas.Application.Commands.UsuarioCommands.CriarUsuario;

public sealed class CriarUsuarioCommandValidator
    : AbstractValidator<CriarUsuarioCommand>
{
    public CriarUsuarioCommandValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty()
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
            .WithMessage("O e-mail deve possuir no máximo 254 caracteres."); ;

        RuleFor(x => x.Senha)
            .NotEmpty()
            .WithMessage("A senha do usuário é obrigatória.")
            .Must(senha => !string.IsNullOrWhiteSpace(senha))
            .WithMessage("A senha não pode conter apenas espaços.")
            .MinimumLength(8)
            .WithMessage("A senha deve possuir no mínimo 8 caracteres.")
            .MaximumLength(128)
            .WithMessage("A senha deve possuir no máximo 128 caracteres.");
    }
}
