// Модель предметной области или ViewModel для передачи данных между MVC и Razor. Сущности могут отображаться в таблицы БД.
namespace FinanceManagement.Models;

public class CurrencyTotalsViewModel
{
    public string CurrencyCode { get; set; } = string.Empty;

    public decimal Income { get; set; }

    public decimal Expense { get; set; }

    public decimal Difference => Income - Expense;
}