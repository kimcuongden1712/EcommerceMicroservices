namespace EcommerceMicroservices.IDP.Infrastructure.Domains.Interfaces;

public interface IUnitOfWork : IDisposable
{
    Task<int> CommitAsync (CancellationToken cancellationToken = default);
}
