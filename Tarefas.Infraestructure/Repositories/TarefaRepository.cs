
using Microsoft.EntityFrameworkCore;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Domain.Tarefas.Entities;
using Tarefas.Infrastructure.Persistence;

namespace Tarefas.Infrastructure.Repositories;

public sealed class TarefaRepository(
    TarefasDbContext context) : ITarefaRepository
{
    public async Task<Tarefa?> ObterTarefaPorIdAsync(
        Guid tarefaId,
        CancellationToken cancellationToken = default)
    {
        return await context.Tarefas
            .FirstOrDefaultAsync(
                t => t.Id == tarefaId,
                cancellationToken);
    }

    public async Task AdicionarAsync(
        Tarefa tarefa,
        CancellationToken cancellationToken = default)
    {
        await context.Tarefas.AddAsync(tarefa, cancellationToken);
    }
}
