using MediatR;

namespace Tarefas.Application.Commands.TarefaCommands.AtribuirUsuarioTarefa;

public sealed record AtribuirUsuarioTarefaCommand(
    Guid TarefaId,
    Guid UsuarioId
) : IRequest<AtribuirUsuarioResultDto>;