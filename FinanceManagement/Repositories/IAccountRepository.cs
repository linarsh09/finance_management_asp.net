// Репозиторный слой: чтение и запись данных через EF Core; интерфейсы позволяют сервисам не зависеть от конкретного хранилища.
using FinanceManagement.Models;

namespace FinanceManagement.Repositories;

public interface IAccountRepository
{
    Task AddAsync(Account account);

    Task<bool> ExistsByNameAsync(int userId, string name);

    Task<List<AccountSummaryViewModel>> GetSummariesAsync(int userId);
}
