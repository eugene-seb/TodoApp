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

    public async Task<IEnumerable<UserAccount>> GetAllAsync()
    {
        return await _context.UserAccounts.ToListAsync();
    }

    public async Task<UserAccount?> GetByIdAsync(int id)
    {
        return await _context.UserAccounts.FindAsync(id);
    }

    public async Task<UserAccount> AddAsync(UserAccount userAccount)
    {
        try
        {
            await _context.UserAccounts.AddAsync(userAccount);
            await _context.SaveChangesAsync();
            
            return userAccount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add a user");
            throw;
        }
    }

    public async Task UpdateAsync(UserAccount userAccount)
    {
        try
        {
            _context.UserAccounts.Update(userAccount);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to update the user {userAccount.Id}");
            throw;
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var userAccount = await _context.UserAccounts.FindAsync(id);

            if (userAccount is not null)
            {
                _context.UserAccounts.Remove(userAccount);
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"An Error occured while deleting the user {id}");
            throw;
        }
    }
}
