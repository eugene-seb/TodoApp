using Domain.Entities;

namespace Application.Interfaces.IRepositories;

public interface IUserAccountRepository
{
    Task<IEnumerable<UserAccount>> GetAllAsync(CancellationToken cancellationToken);

    Task<UserAccount?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<UserAccount> AddAsync(UserAccount userAccount, CancellationToken cancellationToken);

    Task UpdateAsync(UserAccount userAccount, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
