// Репозиторный слой: чтение и запись данных через EF Core; интерфейсы позволяют сервисам не зависеть от конкретного хранилища.
using FinanceManagement.Models;

namespace FinanceManagement.Repositories;

public interface ITransferRepository
{
    Task<List<Account>> GetAccountsAsync(int userId);

    Task<Transfer?> GetByIdAsync(int id, int userId);

    Task AddAsync(Transfer transfer);

    Task DeleteAsync(Transfer transfer);
}