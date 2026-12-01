using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Application.Exceptions;

namespace Tarefas.Application.Commands.TarefaCommands.IniciarTarefa;

public sealed class IniciarTarefaCommandHandler(
    ITarefaRepository tarefaRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<IniciarTarefaCommand, IniciarTarefaResultDto>
{
    public async Task<IniciarTarefaResultDto> Handle(
        IniciarTarefaCommand request,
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

        tarefa.Iniciar();

        await unitOfWork.CommitAsync(cancellationToken);

        return new IniciarTarefaResultDto(
            tarefa.Id,
            tarefa.Titulo,
            tarefa.Status,
            tarefa.Prioridade);
    }
}