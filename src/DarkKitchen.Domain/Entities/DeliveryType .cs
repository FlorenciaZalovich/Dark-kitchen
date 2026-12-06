namespace DarkKitchen.Domain.Entities;

public class DeliveryType
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Cost { get; set; }
}
