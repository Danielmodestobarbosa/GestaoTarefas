using MediatR;

namespace Tarefas.Application.Commands.TarefaCommands.ConcluirTarefa;

public sealed record ConcluirTarefaCommand(
    Guid TarefaId
) : IRequest<ConcluirTarefaResultDto>;