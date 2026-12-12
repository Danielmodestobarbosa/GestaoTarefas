using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Exceptions;
using Tarefas.Domain.Usuarios.ValueObjects;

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

        var nome = new NomeUsuario(request.Nome);
        var email = new Email(request.Email);

        var usuarioExistente = await usuarioRepository.ObterUsuarioPorEmailAsync(
            email.Endereco,
            cancellationToken);

        if (usuarioExistente is not null &&
            usuarioExistente.Id != usuario.Id)
        {
            throw new InvalidOperationException(
                "Já existe um usuário cadastrado com este e-mail.");
        }

        usuario.AtualizarPerfil(nome, email);

        await unitOfWork.CommitAsync(cancellationToken);

        return new AtualizarUsuarioResultDto(
            usuario.Id,
            usuario.Nome,
            usuario.Email,
            usuario.Status);
    }
}
