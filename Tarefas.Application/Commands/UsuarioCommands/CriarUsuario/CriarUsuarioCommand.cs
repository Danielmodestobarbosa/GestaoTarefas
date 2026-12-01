using MediatR;
using Tarefas.Domain.Usuarios.ValueObjects;

namespace Tarefas.Application.Commands.UsuarioCommands.CriarUsuario;

public sealed record CriarUsuarioCommand(
    NomeUsuario Nome,
    Email Email,
    string Senha
) : IRequest<CriarUsuarioResultDto>;