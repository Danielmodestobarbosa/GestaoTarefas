using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Exceptions;

namespace Tarefas.Application.Commands.TarefaCommands.ConcluirTarefa;

public sealed class ConcluirTarefaCommandHandler(
    ITarefaRepository tarefaRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConcluirTarefaCommand, ConcluirTarefaResultDto>
{
    public async Task<ConcluirTarefaResultDto> Handle(
        ConcluirTarefaCommand request,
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

        tarefa.Concluir();

        await unitOfWork.CommitAsync(cancellationToken);

        return new ConcluirTarefaResultDto(
            tarefa.Id,
            tarefa.Titulo,
            tarefa.Status,
            tarefa.Prioridade,
            tarefa.DataConclusao);
    }
}