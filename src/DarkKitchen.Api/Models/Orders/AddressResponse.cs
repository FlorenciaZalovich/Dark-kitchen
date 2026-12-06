using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Api.Models.Orders;

public class AddressResponse
{
    public string Street { get; set; } = string.Empty;
    public string DoorNumber { get; set; } = string.Empty;
    public string? Apartment { get; set; }

    public static AddressResponse FromDomain(Address address) => new()
    {
        Street = address.Street,
        DoorNumber = address.DoorNumber,
        Apartment = address.Apartment
    };
}
