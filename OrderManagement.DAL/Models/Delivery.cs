namespace OrderManagement.DAL.Models;

public class Delivery
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public Order Order { get; set; } = null!;

    public int AddressId { get; set; }

    public Address Address { get; set; } = null!;

    public DateTime DeliveryDate { get; set; }

    public string Status { get; set; } = string.Empty;
}