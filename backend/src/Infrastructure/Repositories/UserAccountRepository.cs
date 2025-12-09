using Application.Interfaces.IRepositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class UserAccountRepository: IUserAccountRepository
{
    private readonly TodoAppDbContext _context;
    private readonly ILogger<UserAccount> _logger;

    public UserAccountRepository(TodoAppDbContext context, ILogger<UserAccount> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<UserAccount>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.UserAccounts.ToListAsync(cancellationToken);
    }

    public async Task<UserAccount?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        return await _context.UserAccounts.FindAsync(id, cancellationToken);
    }

    public async Task<UserAccount> AddAsync(UserAccount userAccount, CancellationToken cancellationToken)
    {
        try
        {
            await _context.UserAccounts.AddAsync(userAccount, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            
            return userAccount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add a user");
            throw;
        }
    }

    public async Task UpdateAsync(UserAccount userAccount, CancellationToken cancellationToken)
    {
        try
        {
            _context.UserAccounts.Update(userAccount);
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to update the user {userAccount.Id}");
            throw;
        }
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken)
    {
        try
        {
            var userAccount = await _context.UserAccounts.FindAsync(id, cancellationToken);

            if (userAccount is not null)
            {
                _context.UserAccounts.Remove(userAccount);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"An Error occured while deleting the user {id}");
            throw;
        }
    }
}
