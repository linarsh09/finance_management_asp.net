// Сервисный слой: сценарии и бизнес-правила. Интерфейс задаёт контракт; реализация координирует репозитории и инфраструктуру.
using FinanceManagement.Models;

namespace FinanceManagement.Services;

public interface IAccountService
{
    Task CreateAsync(int userId, CreateAccountViewModel model);

    Task<List<AccountSummaryViewModel>> GetSummariesAsync(int userId);
}