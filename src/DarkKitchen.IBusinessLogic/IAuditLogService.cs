using DarkKitchen.Domain.Entities;

namespace DarkKitchen.IBusinessLogic;

public interface IAuditLogService
{
    void Log(string entityName, int entityId, string description, string responsibleUser);
    IEnumerable<AuditLog> GetAll(DateTime dateFrom, DateTime dateTo, string entityName, int? entityId = null);
}
