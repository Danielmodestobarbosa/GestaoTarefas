
using MediatR;
using Tarefas.Domain.Usuarios.ValueObjects;

namespace Tarefas.Application.Commands.UsuarioCommands.AutenticarUsuario;

public sealed record AutenticarUsuarioCommand(
    Email Email,
    string Senha
) : IRequest<AutenticarUsuarioResultDto>;