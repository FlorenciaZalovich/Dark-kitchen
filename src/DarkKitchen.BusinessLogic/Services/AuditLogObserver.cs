using DarkKitchen.Domain.Events;
using DarkKitchen.IBusinessLogic;

namespace DarkKitchen.BusinessLogic.Services;

public class AuditLogObserver(IAuditLogService auditLogService) : IProductObserver, IPromotionObserver
{
    private readonly IAuditLogService _auditLogService = auditLogService;

    public void OnProductCreated(int productId, string responsibleUser)
        => _auditLogService.Log("Product", productId, "Product created", responsibleUser);

    public void OnProductUpdated(int productId, string responsibleUser)
        => _auditLogService.Log("Product", productId, "Product updated", responsibleUser);

    public void OnProductDeleted(int productId, string responsibleUser)
        => _auditLogService.Log("Product", productId, "Product deleted", responsibleUser);

    public void OnPromotionCreated(int promotionId, string responsibleUser)
        => _auditLogService.Log("Promotion", promotionId, "Promotion created", responsibleUser);

    public void OnPromotionUpdated(int promotionId, string responsibleUser)
        => _auditLogService.Log("Promotion", promotionId, "Promotion updated", responsibleUser);

    public void OnPromotionDeleted(int promotionId, string responsibleUser)
        => _auditLogService.Log("Promotion", promotionId, "Promotion deleted", responsibleUser);
}
