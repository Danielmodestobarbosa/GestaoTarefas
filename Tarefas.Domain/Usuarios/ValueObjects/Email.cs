
using Tarefas.Domain.Common.Eexceptions;
using Tarefas.Domain.Common.Validations;

namespace Tarefas.Domain.Usuarios.ValueObjects;

public sealed record Email
{
    public string Endereco { get; }

    public Email(string endereco)
    {
        Guard.AgainstNullOrWhiteSpace(
            endereco,
            nameof(endereco),
            "O endereço de email é obrigatório");

        endereco = endereco.Trim();

        Guard.Against<DomainException>(
            !System.Text.RegularExpressions.Regex.IsMatch(
                endereco,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"),
            "O e-mail informado é inválido.");

        Endereco = endereco;
    }

    public override string ToString() => Endereco;
}
