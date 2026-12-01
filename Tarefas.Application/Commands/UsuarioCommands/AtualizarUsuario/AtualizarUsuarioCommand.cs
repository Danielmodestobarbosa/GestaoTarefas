using MediatR;
using Tarefas.Domain.Usuarios.ValueObjects;

namespace Tarefas.Application.Commands.UsuarioCommands.AtualizarUsuario;

public sealed record AtualizarUsuarioCommand(
    Guid UsuarioId,
    NomeUsuario Nome,
    Email Email
) : IRequest<AtualizarUsuarioResultDto>;