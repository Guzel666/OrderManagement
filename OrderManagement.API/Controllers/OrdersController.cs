using Microsoft.AspNetCore.Mvc;
using OrderManagement.BLL.Interfaces;
using OrderManagement.DAL.Models;

namespace OrderManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // Получение всех заказов
    [HttpGet]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        return Ok(orders);
    }

    // Получение заказа по идентификатору
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);

        if (order == null)
        {
            return NotFound();
        }

        return Ok(order);
    }

    // Создание нового заказа
    [HttpPost]
    public async Task<IActionResult> CreateOrder(Order order)
    {
        await _orderService.CreateOrderAsync(order);

        return Ok(order);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOrder(int id, Order order)
    {
        if (id != order.Id)
        {
            return BadRequest();
        }

        var existingOrder = await _orderService.GetOrderByIdAsync(id);

        if (existingOrder == null)
        {
            return NotFound();
        }

        existingOrder.OrderDate = order.OrderDate;
        existingOrder.TotalAmount = order.TotalAmount;
        existingOrder.Status = order.Status;
        existingOrder.CustomerId = order.CustomerId;
        existingOrder.EmployeeId = order.EmployeeId;

        await _orderService.UpdateOrderAsync(existingOrder);

        return Ok(existingOrder);
    }

    // Удаление заказа
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);

        if (order == null)
        {
            return NotFound();
        }

        await _orderService.DeleteOrderAsync(id);

        return NoContent();
    }
}