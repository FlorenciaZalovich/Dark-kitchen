using DarkKitchen.Domain.Entities;

namespace DarkKitchen.IBusinessLogic;

public interface IDeliveryTypeService
{
    DeliveryType Create(DeliveryType deliveryType);
    DeliveryType Update(int id, DeliveryType deliveryType);
    IEnumerable<DeliveryType> GetAll();
}
