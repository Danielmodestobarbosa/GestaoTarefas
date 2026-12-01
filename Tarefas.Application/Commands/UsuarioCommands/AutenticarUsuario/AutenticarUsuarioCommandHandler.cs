
using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Abstractions.Security;
using Tarefas.Domain.Usuarios.Enums;

namespace Tarefas.Application.Commands.UsuarioCommands.AutenticarUsuario;

public sealed class AutenticarUsuarioCommandHandler(
    IUsuarioRepository usuarioRepository,
    IPasswordHasher passwordHasher,
    ITokenService tokenService)
    : IRequestHandler<AutenticarUsuarioCommand, AutenticarUsuarioResultDto>
{
    public async Task<AutenticarUsuarioResultDto> Handle(
        AutenticarUsuarioCommand request,
        CancellationToken cancellationToken)
    {
        var usuario = await usuarioRepository.ObterUsuarioPorEmailAsync(
            request.Email.Endereco,
            cancellationToken);

        if (usuario is null ||
            usuario.Status != StatusUsuario.Ativo ||
            !passwordHasher.VerifyPassword(
                usuario.PasswordHash,
                request.Senha))
        {
            throw new UnauthorizedAccessException(
                "E-mail ou senha inválidos.");
        }

        var accessToken = tokenService.GerarAccessToken(
            usuario.Id,
            usuario.Nome.Nome,
            usuario.Email.Endereco,
            usuario.Perfil);

        return new AutenticarUsuarioResultDto(
            usuario.Id,
            usuario.Nome.Nome,
            usuario.Email.Endereco,
            accessToken);
    }
}

