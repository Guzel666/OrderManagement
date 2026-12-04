namespace OrderManagement.DAL.Models;

public class Address
{
    public int Id { get; set; }

    public string City { get; set; } = string.Empty;

    public string Street { get; set; } = string.Empty;

    public string House { get; set; } = string.Empty;

    public string Apartment { get; set; } = string.Empty;

    public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
}