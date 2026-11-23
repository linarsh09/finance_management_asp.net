// Сервисный слой: сценарии и бизнес-правила. Интерфейс задаёт контракт; реализация координирует репозитории и инфраструктуру.
namespace FinanceManagement.Services;

public interface ICurrencyRules
{
    bool IsSupported(string? currencyCode);

    bool CanTransfer(
        string? fromCurrency,
        string? toCurrency);
}