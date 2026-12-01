using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Exceptions;

namespace Tarefas.Application.Commands.TarefaCommands.CancelarTarefa;

public sealed class CancelarTarefaCommandHandler(
    ITarefaRepository tarefaRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelarTarefaCommand, CancelarTarefaResultDto>
{
    public async Task<CancelarTarefaResultDto> Handle(
        CancelarTarefaCommand request,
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

        tarefa.Cancelar();

        await unitOfWork.CommitAsync(cancellationToken);

        return new CancelarTarefaResultDto(
            tarefa.Id,
            tarefa.Titulo,
            tarefa.Status,
            tarefa.Prioridade);
    }
}