namespace DarkKitchen.Domain.Entities;

public class OrderProduct
{
    private const string QuantityErrorMessage = "Quantity must be greater than 0.";

    private int _quantity;
    public int Id { get; set; }

    public Product Product { get; set; } = null!;

    public int Quantity
    {
        get
        {
            return _quantity;
        }

        set
        {
            ValidateQuantity(value);
            _quantity = value;
        }
    }

    private void ValidateQuantity(int quantity)
    {
        if(quantity <= 0)
        {
            throw new ArgumentException(QuantityErrorMessage);
        }
    }
}
