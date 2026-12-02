using MediatR;

namespace Tarefas.Application.Commands.UsuarioCommands.AtualizarUsuario;

public sealed record AtualizarUsuarioCommand(
    Guid UsuarioId,
    string Nome,
    string Email
) : IRequest<AtualizarUsuarioResultDto>;