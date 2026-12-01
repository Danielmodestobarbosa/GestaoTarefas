using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Exceptions;

namespace Tarefas.Application.Commands.TarefaCommands.AtualizarTarefa;

public sealed class AtualizarTarefaCommandHandler(
    ITarefaRepository tarefaRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AtualizarTarefaCommand, AtualizarTarefaResultDto>
{
    public async Task<AtualizarTarefaResultDto> Handle(
        AtualizarTarefaCommand request,
        CancellationToken cancellationToken = default)
    {
        var tarefa = await tarefaRepository.ObterTarefaPorIdAsync(
            request.TarefaId,
            cancellationToken);

        if (tarefa is null)
        {
            throw new NotFoundException(
                "Tarefa não encontrada");
        }

        tarefa.Atualizar(
            request.Titulo,
            request.Descricao,
            request.Prioridade);

        await unitOfWork.CommitAsync(cancellationToken);

        return new AtualizarTarefaResultDto(
            tarefa.Id,
            tarefa.Titulo,
            tarefa.Descricao,
            tarefa.Prioridade);
    }
}