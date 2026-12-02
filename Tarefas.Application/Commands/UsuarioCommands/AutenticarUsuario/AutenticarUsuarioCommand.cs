using MediatR;


namespace Tarefas.Application.Commands.UsuarioCommands.AutenticarUsuario;

public sealed record AutenticarUsuarioCommand(
    string Email,
    string Senha
) : IRequest<AutenticarUsuarioResultDto>;