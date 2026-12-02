
using Tarefas.Domain.Common.Eexceptions;
using Tarefas.Domain.Common.Validations;

namespace Tarefas.Domain.Usuarios.ValueObjects;

public sealed record NomeUsuario
{
    public string Nome { get; }

    public NomeUsuario(string nome)
    {
        Guard.AgainstNullOrWhiteSpace(
            nome,
            nameof(nome),
            "O nome do usuário não pode ser nulo ou vazio.");

        nome = nome.Trim();

        Guard.Against<DomainException>(
            nome.Length < 3 || nome.Length > 100,
            "O nome deve possuir entre 3 e 100 caracteres.");

        Nome = nome;
    }

    public override string ToString() => Nome;
}


