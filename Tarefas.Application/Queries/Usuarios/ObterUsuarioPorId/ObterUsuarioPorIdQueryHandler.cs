using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Queries.Usuarios.DTOs;

namespace Tarefas.Application.Queries.Usuarios.ObterUsuarioPorId;

public sealed class ObterUsuarioPorIdQueryHandler(
    IUsuarioQueryRepository usuarioQueryRepository)
    : IRequestHandler<ObterUsuarioPorIdQuery, ObterUsuarioPorIdResultDto?>
{
    public Task<ObterUsuarioPorIdResultDto?> Handle(
        ObterUsuarioPorIdQuery request,
        CancellationToken cancellationToken)
    {
        return usuarioQueryRepository.ObterPorIdAsync(
            request.UsuarioId,
            cancellationToken);
    }
}