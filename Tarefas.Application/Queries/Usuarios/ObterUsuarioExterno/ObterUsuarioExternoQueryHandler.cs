using MediatR;
using Tarefas.Application.Queries.Usuarios.DTOs;
using Tarefas.Application.Queries.Usuarios.ObterUsuarioExterno;
using Tarefas.Domain.Integration.Usuarios;

public sealed class ObterUsuarioExternoQueryHandler(
    IUsuarioGateway usuarioGateway)
    : IRequestHandler<ObterUsuarioExternoQuery, ObterUsuarioExternoResultDto?>
{
    public async Task<ObterUsuarioExternoResultDto?> Handle(
        ObterUsuarioExternoQuery request,
        CancellationToken cancellationToken)
    {
        var usuarioExterno = await usuarioGateway.ObterUsuarioPorIdAsync(
            request.UsuarioId,
            cancellationToken);

        if (usuarioExterno is null)
            return null;

        return new ObterUsuarioExternoResultDto(
            usuarioExterno.Id,
            usuarioExterno.Nome,
            usuarioExterno.Email);
    }
}