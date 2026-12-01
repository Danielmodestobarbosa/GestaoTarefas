
using Microsoft.EntityFrameworkCore;
using Tarefas.Application.Abstractions.Persistence;
using Tarefas.Domain.Usuarios.Entities;
using Tarefas.Infrastructure.Persistence;

namespace Tarefas.Infrastructure.Repositories;

public sealed class UsuarioRepository(
    TarefasDbContext context) : IUsuarioRepository
{
    public async Task<Usuario?> ObterUsuarioPorIdAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        return await context.Usuarios
            .FirstOrDefaultAsync(
                u => u.Id == usuarioId,
                cancellationToken);
    }
    public async Task<Usuario?> ObterUsuarioPorEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await context.Usuarios
            .FirstOrDefaultAsync(
                u => u.Email.Endereco == email,
                cancellationToken);
    }

    public async Task AdicionarAsync(
        Usuario usuario,
        CancellationToken cancellationToken = default)
    {
        await context.Usuarios.AddAsync(usuario, cancellationToken);
    }
}
