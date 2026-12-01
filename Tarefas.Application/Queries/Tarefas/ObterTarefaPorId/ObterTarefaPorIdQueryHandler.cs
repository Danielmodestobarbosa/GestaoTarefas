
using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Queries.Tarefas.DTOs;

namespace Tarefas.Application.Queries.Tarefas.ObterTarefaPorIdQuery;

public sealed class ObterTarefaPorIdQueryHandler(
    ITarefaQueryRepository queryRepo)
    : IRequestHandler<ObterTarefaPorIdQuery, ObterTarefaPorIdResultDto?>
{
    public Task<ObterTarefaPorIdResultDto?> Handle(
        ObterTarefaPorIdQuery request,
        CancellationToken cancellationToken)
    {
        return queryRepo.ObterPorIdAsync(
            request.TarefaId,
            cancellationToken);
    }
}
