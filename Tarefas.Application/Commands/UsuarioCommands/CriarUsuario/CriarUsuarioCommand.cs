using MediatR;

namespace Tarefas.Application.Commands.UsuarioCommands.CriarUsuario;

public sealed record CriarUsuarioCommand(
    string Nome,
    string Email,
    string Senha
) : IRequest<CriarUsuarioResultDto>;