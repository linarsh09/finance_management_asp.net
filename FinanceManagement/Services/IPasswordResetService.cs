// Сервисный слой: сценарии и бизнес-правила. Интерфейс задаёт контракт; реализация координирует репозитории и инфраструктуру.
using FinanceManagement.DTO;

namespace FinanceManagement.Services;

public interface IPasswordResetService
{
    Task<OperationResult> SendCodeAsync(ForgotPasswordDto model);

    Task<OperationResult> ResetAsync(ResetPasswordDto model);
}