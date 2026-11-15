
namespace ProjectManagement.Application.Interfaces;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
}

