
using OrderManagement.BLL.Interfaces;
using OrderManagement.DAL.Models;
using OrderManagement.DAL.Repositories;

namespace OrderManagement.BLL.Services;

public class OrderService : IOrderService
{
    private readonly OrderRepository _orderRepository;

    public OrderService(OrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    // Получение всех заказов
    public async Task<List<Order>> GetAllOrdersAsync()
    {
        return await _orderRepository.GetAllOrdersAsync();
    }

    // Получение заказа по идентификатору
    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        return await _orderRepository.GetOrderByIdAsync(id);
    }

    // Создание заказа
    public async Task CreateOrderAsync(Order order)
    {
        await _orderRepository.AddAsync(order);
    }

    // Изменение заказа
    public async Task UpdateOrderAsync(Order order)
    {
        await _orderRepository.UpdateAsync(order);
    }

    // Удаление заказа
    public async Task DeleteOrderAsync(int id)
    {
        await _orderRepository.DeleteAsync(id);
    }
}
