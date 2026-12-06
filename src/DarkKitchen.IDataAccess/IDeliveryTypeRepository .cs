using DarkKitchen.Domain.Entities;

namespace DarkKitchen.IDataAccess;

public interface IDeliveryTypeRepository
{
    DeliveryType Add(DeliveryType deliveryType);
    DeliveryType? GetById(int id);
    IEnumerable<DeliveryType> GetAll();
    DeliveryType Update(DeliveryType deliveryType);
    bool Exists(int id);
}
