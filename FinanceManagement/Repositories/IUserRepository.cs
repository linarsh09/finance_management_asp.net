// Репозиторный слой: чтение и запись данных через EF Core; интерфейсы позволяют сервисам не зависеть от конкретного хранилища.
using FinanceManagement.Models;

namespace FinanceManagement.Repositories;

public interface IUserRepository
{
    Task<bool> LoginExistsAsync(string login);

    Task<bool> EmailExistsAsync(string email);

    Task<User?> FindByLoginOrEmailAsync(string loginOrEmail);

    Task AddAsync(User user);

    Task SaveChangesAsync();

    Task<User?> FindByEmailAsync(string email);

    Task<T> ExecuteSerializableAsync<T>(Func<Task<T>> action);

    Task<User?> FindByIdAsync(int id);
}