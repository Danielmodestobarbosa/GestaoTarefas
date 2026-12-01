
using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Common.Pagination;
using Tarefas.Application.Queries.Usuarios.DTOs;

namespace Tarefas.Application.Queries.Usuarios.ObterUsuarios;

public sealed class ObterUsuariosQueryHandler(
    IUsuarioQueryRepository usuarioQueryRepository)
    : IRequestHandler<ObterUsuariosQuery, PagedResult<ObterUsuariosResultDto>>
{
    public Task<PagedResult<ObterUsuariosResultDto>> Handle(
        ObterUsuariosQuery request,
        CancellationToken cancellationToken)
    {
        return usuarioQueryRepository.ListarAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
