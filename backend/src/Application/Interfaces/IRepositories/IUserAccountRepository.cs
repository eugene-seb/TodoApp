using System;
using Domain.Entities;

namespace Application.Interfaces.IRepositories;

public interface IUserAccount
{
    Task<IEnumerable<UserAccount>> GetAllAsync();

    Task<UserAccount?> GetByIdAsync(int id);

    Task AddAsync(UserAccount user);

    Task UpdateAsync(UserAccount user);

    Task DeleteAsync(int id);
}
