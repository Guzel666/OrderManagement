using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrderManagement.DAL.Repositories;

public interface IRepository<T> where T : class
{
    // Получение всех записей
    Task<List<T>> GetAllAsync();

    // Получение записи по идентификатору
    Task<T?> GetByIdAsync(int id);

    // Добавление новой записи
    Task AddAsync(T entity);

    // Изменение записи
    Task UpdateAsync(T entity);

    // Удаление записи по идентификатору
    Task DeleteAsync(int id);
}