// Репозиторный слой: чтение и запись данных через EF Core; интерфейсы позволяют сервисам не зависеть от конкретного хранилища.
using FinanceManagement.Models;

namespace FinanceManagement.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetByUserIdAsync(int userId);
    Task AddAsync(Category category);
}