using MediatR;
using Tarefas.Domain.Usuarios.ValueObjects;

namespace Tarefas.Application.Commands.UsuarioCommands.CriarUsuario;

public sealed record CriarUsuarioCommand(
    string Nome,
    string Email,
    string Senha
) : IRequest<CriarUsuarioResultDto>;