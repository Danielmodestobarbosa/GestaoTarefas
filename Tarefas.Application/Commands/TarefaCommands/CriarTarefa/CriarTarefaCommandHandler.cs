using MediatR;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Domain.Tarefas.Entities;

namespace Tarefas.Application.Commands.TarefaCommands.CriarTarefa;

public sealed class CriarTarefaCommandHandler(
    ITarefaRepository tarefaRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CriarTarefaCommand, CriarTarefaResultDto>
{
    public async Task<CriarTarefaResultDto> Handle(
        CriarTarefaCommand request,
        CancellationToken cancellationToken)
    {
        var tarefa = new Tarefa(
            request.Titulo,
            request.Descricao,
            request.Prioridade);

        await tarefaRepository.AdicionarAsync(
            tarefa,
            cancellationToken);

        await unitOfWork.CommitAsync(cancellationToken);

        return new CriarTarefaResultDto(
            tarefa.Id,
            tarefa.Titulo,
            tarefa.Descricao,
            tarefa.Prioridade);
    }
}