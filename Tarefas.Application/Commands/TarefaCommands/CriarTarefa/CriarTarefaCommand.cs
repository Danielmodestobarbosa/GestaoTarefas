using MediatR;
using Tarefas.Domain.Tarefas.Enums;

namespace Tarefas.Application.Commands.TarefaCommands.CriarTarefa;

public sealed record CriarTarefaCommand(
    string Titulo,
    string Descricao,
    PrioridadeTarefa Prioridade
) : IRequest<CriarTarefaResultDto>;
