using System;
using Domain.Entities;

namespace Application.Interfaces.IRepositories;

public interface IUserAccountRepository
{
    Task<IEnumerable<UserAccount>> GetAllAsync();

    Task<UserAccount?> GetByIdAsync(int id);

    Task<UserAccount> AddAsync(UserAccount userAccount);

    Task UpdateAsync(UserAccount userAccount);

    Task DeleteAsync(int id);
}
