using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using DarkKitchen.IDataAccess;

namespace DarkKitchen.BusinessLogic.Services;

public class DeliveryTypeService(IDeliveryTypeRepository repository) : IDeliveryTypeService
{
    private readonly IDeliveryTypeRepository _repository = repository;

    public DeliveryType Create(DeliveryType deliveryType)
    {
        ValidateName(deliveryType.Name);
        ValidateCost(deliveryType.Cost);
        return _repository.Add(deliveryType);
    }

    public DeliveryType Update(int id, DeliveryType deliveryType)
    {
        if(!_repository.Exists(id))
        {
            throw new KeyNotFoundException($"DeliveryType with id {id} not found.");
        }

        ValidateName(deliveryType.Name);
        ValidateCost(deliveryType.Cost);
        deliveryType.Id = id;
        return _repository.Update(deliveryType);
    }

    public IEnumerable<DeliveryType> GetAll()
        => _repository.GetAll();

    private void ValidateName(string name)
    {
        if(string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Delivery type name cannot be empty.");
        }
    }

    private void ValidateCost(decimal cost)
    {
        if(cost <= 0)
        {
            throw new ArgumentException("Delivery type cost must be greater than zero.");
        }
    }
}
