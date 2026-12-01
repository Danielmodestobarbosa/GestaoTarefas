using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Abstractions.Security;
using Tarefas.Domain.Usuarios.Entities;

namespace Tarefas.Application.Commands.UsuarioCommands.CriarUsuario;

public sealed class CriarUsuarioCommandHandler(
    IUsuarioRepository usuarioRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher)
    : IRequestHandler<CriarUsuarioCommand, CriarUsuarioResultDto>
{
    public async Task<CriarUsuarioResultDto> Handle(
        CriarUsuarioCommand request,
        CancellationToken cancellationToken = default)
    {
        var usuario = new Usuario(
            request.Nome,
            request.Email);

        var passwordHash = passwordHasher.HashPassword(request.Senha);

        usuario.DefinirSenha(passwordHash);

        await usuarioRepository.AdicionarAsync(
            usuario,
            cancellationToken);

        await unitOfWork.CommitAsync(cancellationToken);

        return new CriarUsuarioResultDto(
            usuario.Id,
            usuario.Nome,
            usuario.Email,
            usuario.Status);
    }
}