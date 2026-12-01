using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Common.Pagination;
using Tarefas.Application.Queries.Tarefas.DTOs;

namespace Tarefas.Application.Queries.Tarefas.ListarTarefas;

public sealed class ListarTarefasQueryHandler(
    ITarefaQueryRepository queryRepo)
    : IRequestHandler<
        ListarTarefasQuery,
        PagedResult<TarefaResumoDto>>
{
    public Task<PagedResult<TarefaResumoDto>> Handle(
        ListarTarefasQuery request,
        CancellationToken cancellationToken)
    {
        return queryRepo.ListarAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
