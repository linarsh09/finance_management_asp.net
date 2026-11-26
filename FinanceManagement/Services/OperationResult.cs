// Сервисный слой: сценарии и бизнес-правила. Интерфейс задаёт контракт; реализация координирует репозитории и инфраструктуру.
namespace FinanceManagement.Services;

public record OperationResult(
    bool Success,
    string? Error = null,
    string? Field = null);