using EcommerceMicroservices.IDP.Infrastructure.Domains.Interfaces;
using EcommerceMicroservices.IDP.Infrastructure.Persistence;

namespace EcommerceMicroservices.IDP.Infrastructure.Domains;

public class UnitOfWork : IUnitOfWork
{
    private readonly EcommerceIdentityContext _context;

    public UnitOfWork (EcommerceIdentityContext context)
    {
        _context = context;
    }

    public Task<int> CommitAsync (CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose ()
    {
        _context.Dispose();
    }
}