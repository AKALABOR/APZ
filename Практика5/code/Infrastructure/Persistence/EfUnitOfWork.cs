using ArchPZ.Demo.Application.Common;

namespace ArchPZ.Demo.Infrastructure.Persistence;

public sealed class EfUnitOfWork : IUnitOfWork
{
    private readonly Func<CancellationToken, Task<int>> _commitAsync;

    public EfUnitOfWork(Func<CancellationToken, Task<int>> commitAsync)
    {
        _commitAsync = commitAsync;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct) => _commitAsync(ct);
}
