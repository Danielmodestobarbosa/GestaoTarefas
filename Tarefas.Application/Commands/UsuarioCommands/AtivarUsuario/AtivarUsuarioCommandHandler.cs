using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Exceptions;

namespace Tarefas.Application.Commands.UsuarioCommands.AtivarUsuario;

public sealed class AtivarUsuarioCommandHandler(
    IUsuarioRepository usuarioRepository, 
    IUnitOfWork unitOfWork)
    : IRequestHandler<AtivarUsuarioCommand, AtivarUsuarioResultDto>
{
    public async Task<AtivarUsuarioResultDto> Handle (
        AtivarUsuarioCommand request, 
        CancellationToken cancellationToken)
    {
        var usuario = await usuarioRepository.ObterUsuarioPorIdAsync(
            request.UsuarioId,
            cancellationToken);

        if(usuario is null)
        {
            throw new NotFoundException(
                "Usuario não encontrado");
        }

        usuario.AtivarUsuario();

        await unitOfWork.CommitAsync(cancellationToken);

        return new AtivarUsuarioResultDto(
            usuario.Id,
            usuario.Nome,
            usuario.Email,
            usuario.Status);
    }
}

