using MediatR;
using Tarefas.Domain.Tarefas.Enums;

namespace Tarefas.Application.Commands.TarefaCommands.AtualizarTarefa;

public sealed record AtualizarTarefaCommand(
    Guid TarefaId,
    string Titulo,
    string? Descricao,
    PrioridadeTarefa Prioridade
) : IRequest<AtualizarTarefaResultDto>;

