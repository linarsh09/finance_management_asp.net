// Модель предметной области или ViewModel для передачи данных между MVC и Razor. Сущности могут отображаться в таблицы БД.
namespace FinanceManagement.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
