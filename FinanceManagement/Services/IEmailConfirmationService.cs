// Сервисный слой: сценарии и бизнес-правила. Интерфейс задаёт контракт; реализация координирует репозитории и инфраструктуру.
using FinanceManagement.DTO;

namespace FinanceManagement.Services;

public interface IEmailConfirmationService
{
    Task<OperationResult> SendCodeAsync(string email);

    Task<OperationResult> ConfirmAsync(ConfirmEmailDto model);
}