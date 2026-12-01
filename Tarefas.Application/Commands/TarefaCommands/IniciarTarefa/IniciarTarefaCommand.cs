using MediatR;

namespace Tarefas.Application.Commands.TarefaCommands.IniciarTarefa;

public sealed record IniciarTarefaCommand(
    Guid TarefaId
) : IRequest<IniciarTarefaResultDto>;