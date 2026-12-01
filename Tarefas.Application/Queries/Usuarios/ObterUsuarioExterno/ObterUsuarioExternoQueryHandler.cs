
using MediatR;
using Tarefas.Application.Queries.Usuarios.DTOs;
using Tarefas.Domain.Integration.Usuarios;

namespace Tarefas.Application.Queries.Usuarios.ObterUsuarioExterno;

public sealed class ObterUsuarioExternoQueryHandler(
    IUsuarioGateway usuarioGateway,
    UsuarioAcl usuarioAcl)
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

        var usuarioTraduzido = usuarioAcl.TraduzirUsuario(usuarioExterno);

        return new ObterUsuarioExternoResultDto(
            usuarioExterno.Id,
            usuarioTraduzido.Nome,
            usuarioTraduzido.Email);
    }
}
