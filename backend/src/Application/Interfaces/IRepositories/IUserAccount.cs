using Domain.Entities;

namespace Application.Interfaces.IRepositories;

public interface IUserAccountRepository
{
    Task<IEnumerable<UserAccount>> GetAllAsync(CancellationToken cancellationToken);

    Task<UserAccount?> GetByIdAsync(string id, CancellationToken cancellationToken);

    Task<UserAccount> AddAsync(UserAccount userAccount, CancellationToken cancellationToken);

    Task UpdateAsync(UserAccount userAccount, CancellationToken cancellationToken);

    Task DeleteAsync(string id, CancellationToken cancellationToken);
}
