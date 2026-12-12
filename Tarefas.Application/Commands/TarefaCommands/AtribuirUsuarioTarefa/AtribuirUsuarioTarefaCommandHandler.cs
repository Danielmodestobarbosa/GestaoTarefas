using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Exceptions;
using Tarefas.Domain.Common.Eexceptions;
using Tarefas.Domain.Usuarios.Enums;

namespace Tarefas.Application.Commands.TarefaCommands.AtribuirUsuarioTarefa;

public sealed class AtribuirUsuarioTarefaCommandHandler(
    ITarefaRepository tarefaRepository,
    IUsuarioRepository usuarioRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AtribuirUsuarioTarefaCommand, AtribuirUsuarioResultDto>
{
    public async Task<AtribuirUsuarioResultDto> Handle(
        AtribuirUsuarioTarefaCommand request,
        CancellationToken cancellationToken)
    {
        var tarefa = await tarefaRepository.ObterTarefaPorIdAsync(
            request.TarefaId,
            cancellationToken);

        if (tarefa is null)
        {
            throw new NotFoundException(
                "Tarefa não encontrada");
        }

        var usuario = await usuarioRepository.ObterUsuarioPorIdAsync(
            request.UsuarioId,
            cancellationToken);

        if (usuario is null)
        {
            throw new NotFoundException(
                "Usuário não encontrado");
        }

        if (usuario.Status != StatusUsuario.Ativo)
        {
            throw new DomainException(
                "Não é possível atribuir uma tarefa a um usuário inativo.");
        }

        tarefa.AtribuirUsuario(usuario.Id);

        await unitOfWork.CommitAsync(cancellationToken);

        return new AtribuirUsuarioResultDto(
            tarefa.Id,
            usuario.Id,
            tarefa.DataAtualizacao);
    }
}