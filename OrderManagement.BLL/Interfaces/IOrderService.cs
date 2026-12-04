
using OrderManagement.DAL.Models;

namespace OrderManagement.BLL.Interfaces;

public interface IOrderService
{
    // Получение списка всех заказов
    Task<List<Order>> GetAllOrdersAsync();

    // Получение заказа по идентификатору
    Task<Order?> GetOrderByIdAsync(int id);

    // Создание нового заказа
    Task CreateOrderAsync(Order order);

    // Изменение заказа
    Task UpdateOrderAsync(Order order);

    // Удаление заказа
    Task DeleteOrderAsync(int id);
}
