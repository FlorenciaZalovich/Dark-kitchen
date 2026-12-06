using DarkKitchen.Domain.Entities;
namespace DarkKitchen.IDataAccess;
public interface IAuditLogRepository
{
    AuditLog Add(AuditLog auditLog);
    IEnumerable<AuditLog> GetAll(DateTime dateFrom, DateTime dateTo, string entityName, int? entityId = null);
}
