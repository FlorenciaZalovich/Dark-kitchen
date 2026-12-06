namespace DarkKitchen.Domain.Entities;

public class Address
{
    public int Id { get; set; }

    private string _street = string.Empty;
    private string _doorNumber = string.Empty;

    public string Street
    {
        get => _street;
        set
        {
            if(string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Street cannot be null or empty.");
            }

            _street = value;
        }
    }

    public string DoorNumber
    {
        get => _doorNumber;
        set
        {
            if(string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Door number cannot be null or empty.");
            }

            _doorNumber = value;
        }
    }

    public string? Apartment { get; set; }
}
