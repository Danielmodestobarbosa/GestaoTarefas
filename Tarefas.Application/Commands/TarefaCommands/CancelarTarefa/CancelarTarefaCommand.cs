using MediatR;

namespace Tarefas.Application.Commands.TarefaCommands.CancelarTarefa;

public sealed record CancelarTarefaCommand(
    Guid TarefaId
) : IRequest<CancelarTarefaResultDto>;