// Репозиторный слой: чтение и запись данных через EF Core; интерфейсы позволяют сервисам не зависеть от конкретного хранилища.
using FinanceManagement.Data;
using FinanceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceManagement.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly FinanceDbContext _context;

    public AccountRepository(FinanceDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Account account)
    {
        _context.Accounts.Add(account);
        await _context.SaveChangesAsync();
    }

    public Task<bool> ExistsByNameAsync(int userId, string name)
    {
        return _context.Accounts.AnyAsync(a =>
            a.UserId == userId && a.Name.ToLower() == name.ToLower());
    }

    public Task<List<AccountSummaryViewModel>> GetSummariesAsync(int userId)
    {
        return _context.Accounts
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderBy(a => a.Name)
            .Select(a => new AccountSummaryViewModel
            {
                Id = a.Id,
                Name = a.Name,
                CurrencyCode = a.CurrencyCode,

                Balance =
                    (a.Transactions
                        .Sum(t => (decimal?)(
                            t.Type == TransactionType.Income
                                ? t.Amount
                                : -t.Amount)) ?? 0m)

                    + (_context.Transfers
                        .Where(t => t.ToAccountId == a.Id)
                        .Sum(t => (decimal?)t.Amount) ?? 0m)

                    - (_context.Transfers
                        .Where(t => t.FromAccountId == a.Id)
                        .Sum(t => (decimal?)t.Amount) ?? 0m)
            })
            .ToListAsync();
    }
}
