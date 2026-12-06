using DarkKitchen.Domain.Entities;
using DarkKitchen.IDataAccess;

namespace DarkKitchen.DataAccess;

public class DeliveryTypeRepository(DarkKitchenContext context) : IDeliveryTypeRepository
{
    private readonly DarkKitchenContext _context = context;

    public DeliveryType Add(DeliveryType deliveryType)
    {
        _context.DeliveryTypes.Add(deliveryType);
        _context.SaveChanges();
        return deliveryType;
    }

    public DeliveryType? GetById(int id)
        => _context.DeliveryTypes.Find(id);

    public IEnumerable<DeliveryType> GetAll()
        => _context.DeliveryTypes.ToList();

    public DeliveryType Update(DeliveryType deliveryType)
    {
        var existing = _context.DeliveryTypes.Find(deliveryType.Id)
            ?? throw new KeyNotFoundException($"DeliveryType with id {deliveryType.Id} not found.");
        existing.Name = deliveryType.Name;
        existing.Cost = deliveryType.Cost;
        _context.SaveChanges();
        return existing;
    }

    public bool Exists(int id)
        => _context.DeliveryTypes.Any(d => d.Id == id);
}
