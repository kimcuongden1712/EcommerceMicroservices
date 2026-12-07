using AutoMapper;
using EcommerceMicroservices.IDP.Infrastructure.Domains.Interfaces;
using EcommerceMicroservices.IDP.Infrastructure.Entities;
using EcommerceMicroservices.IDP.Infrastructure.Persistence;
using EcommerceMicroservices.IDP.Infrastructure.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;

namespace EcommerceMicroservices.IDP.Infrastructure.Repositories;

public class RepositoryManager : IRepositoryManager
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly EcommerceIdentityContext _dbContext;
    private readonly Lazy<IPermissionRepository> _permissionRepository;
    private readonly IMapper _mapper;

    public RepositoryManager (EcommerceIdentityContext dbContext, IUnitOfWork unitOfWork, UserManager<User> userManager,
        RoleManager<IdentityRole> roleManager, IMapper mapper)
    {
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
        UserManager = userManager;
        RoleManager = roleManager;
        _mapper = mapper;

        _permissionRepository = new Lazy<IPermissionRepository>(() =>
            new PermissionRepository(_dbContext, _unitOfWork, userManager, _mapper));
    }

    public UserManager<User> UserManager
    {
        get;
    }
    public RoleManager<IdentityRole> RoleManager
    {
        get;
    }
    public IPermissionRepository Permission => _permissionRepository.Value;

    public Task<int> SaveAsync ()
        => _unitOfWork.CommitAsync();

    public Task<IDbContextTransaction> BeginTransactionAsync ()
        => _dbContext.Database.BeginTransactionAsync();

    public Task EndTransactionAsync ()
        => _dbContext.Database.CommitTransactionAsync();

    public void RollbackTransaction ()
        => _dbContext.Database.RollbackTransactionAsync();
}