using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Exceptions;

namespace Tarefas.Application.Commands.UsuarioCommands.AtualizarUsuario;

public sealed class AtualizarUsuarioCommandHandler(
    IUsuarioRepository usuarioRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AtualizarUsuarioCommand, AtualizarUsuarioResultDto>
{
    public async Task<AtualizarUsuarioResultDto> Handle(
        AtualizarUsuarioCommand request,
        CancellationToken cancellationToken = default)
    {
        var usuario = await usuarioRepository.ObterUsuarioPorIdAsync(
            request.UsuarioId,
            cancellationToken);

        if (usuario is null)
        {
            throw new NotFoundException(
                "Usuario não encontrado");
        }

        usuario.AtualizarPerfil(
            request.Nome,
            request.Email);

        await unitOfWork.CommitAsync(cancellationToken);

        return new AtualizarUsuarioResultDto(
            usuario.Id,
            usuario.Nome,
            usuario.Email,
            usuario.Status);
    }
}
