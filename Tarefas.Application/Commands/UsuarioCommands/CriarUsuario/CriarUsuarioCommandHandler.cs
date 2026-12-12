using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Abstractions.Security;
using Tarefas.Domain.Usuarios.Entities;
using Tarefas.Domain.Usuarios.ValueObjects;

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
        var nome = new NomeUsuario(request.Nome);
        var email = new Email(request.Email);

        var usuarioExistente = await usuarioRepository.ObterUsuarioPorEmailAsync(
            email.Endereco,
            cancellationToken);

        if (usuarioExistente is not null)
        {
            throw new InvalidOperationException(
                "Já existe um usuário cadastrado com este e-mail.");
        }

        var usuario = new Usuario(nome, email);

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