
using Microsoft.EntityFrameworkCore.Storage;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Infrastructure.Persistence;

namespace Tarefas.Infrastructure.Repositories;

public sealed class UnitOfWork(
    TarefasDbContext context) : IUnitOfWork, IAsyncDisposable
{
    private IDbContextTransaction? _transaction;

    public async Task BeginTransactionAsync(
        CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
            throw new InvalidOperationException(
                "Já existe uma transação em andamento.");

        if (context.Database.CurrentTransaction is not null)
            throw new InvalidOperationException(
                "O DbContext já participa de uma transação.");

        _transaction = await context.Database
            .BeginTransactionAsync(cancellationToken);
    }

    public async Task<int> CommitAsync(
        CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
        {
            return await context.SaveChangesAsync(
                cancellationToken);
        }

        var transaction = _transaction;

        try
        {
            var result = await context.SaveChangesAsync(
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return result;
        }
        catch (Exception exception)
        {
            try
            {
                await transaction.RollbackAsync(
                    CancellationToken.None);
            }
            catch (Exception rollbackException)
            {
                throw new AggregateException(
                    "Falha ao confirmar a transação e também ao executar rollback.",
                    exception,
                    rollbackException);
            }

            throw;
        }
        finally
        {
            _transaction = null;

            await transaction.DisposeAsync();
        }
    }

    public async Task RollBackAsync(
        CancellationToken cancellationToken = default)
    {
        var transaction = _transaction;

        if (transaction is null)
            return;

        try
        {
            await transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            _transaction = null;

            await transaction.DisposeAsync();
        }
    }

    public async ValueTask DisposeAsync()
    {
        var transaction = _transaction;

        if (transaction is null)
            return;

        try
        {
            await transaction.RollbackAsync(
                CancellationToken.None);
        }
        finally
        {
            _transaction = null;

            await transaction.DisposeAsync();
        }
    }
}


