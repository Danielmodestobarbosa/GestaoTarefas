using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Exceptions;

namespace Tarefas.Application.Commands.UsuarioCommands.DesativarUsuario;

public sealed class DesativarUsuarioCommandHandler(
    IUsuarioRepository usuarioRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DesativarUsuarioCommand, DesativarUsuarioResultDto>
{
    public async Task<DesativarUsuarioResultDto> Handle (
        DesativarUsuarioCommand request, 
        CancellationToken cancellationToken = default)
    {
        var usuario = await usuarioRepository.ObterUsuarioPorIdAsync(
            request.UsuarioId,
            cancellationToken);

        if(usuario is null)
        {
            throw new NotFoundException(
                "Usuario não encontrado");
        }

        usuario.DesativarPerfil();

        await unitOfWork.CommitAsync(cancellationToken);

        return new DesativarUsuarioResultDto(
            usuario.Id,
            usuario.Nome,
            usuario.Email,
            usuario.Status);
    }
}

