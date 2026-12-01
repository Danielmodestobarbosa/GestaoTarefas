using MediatR;

namespace Tarefas.Application.Commands.UsuarioCommands.DesativarUsuario;

public sealed record DesativarUsuarioCommand(
    Guid UsuarioId
) : IRequest<DesativarUsuarioResultDto>;