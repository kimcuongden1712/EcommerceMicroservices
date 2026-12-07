using EcommerceMicroservices.IDP.Infrastructure.Domains.Interfaces;

namespace EcommerceMicroservices.IDP.Infrastructure.Domains;

public abstract class EntityBase<TKey> : IEntityBase<TKey>
{
    public TKey Id
    {
        get; set;
    }
}