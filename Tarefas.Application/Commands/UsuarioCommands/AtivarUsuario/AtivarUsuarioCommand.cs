using MediatR;

namespace Tarefas.Application.Commands.UsuarioCommands.AtivarUsuario;

public sealed record AtivarUsuarioCommand(
    Guid UsuarioId
) : IRequest<AtivarUsuarioResultDto>;