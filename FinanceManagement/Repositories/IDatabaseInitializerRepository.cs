// Репозиторный слой: чтение и запись данных через EF Core; интерфейсы позволяют сервисам не зависеть от конкретного хранилища.
namespace FinanceManagement.Repositories;

public interface IDatabaseInitializerRepository
{
    Task InitializeAsync();
}