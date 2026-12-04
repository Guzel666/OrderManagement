
namespace OrderManagement.DAL.Models;

public class Order
{
    public int Id { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = string.Empty;

    // Связь с покупателем
    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    // Связь с сотрудником
    public int EmployeeId { get; set; }

    public Employee? Employee { get; set; }

    // Позиции заказа
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
