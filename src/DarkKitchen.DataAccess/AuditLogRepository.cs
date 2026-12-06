using DarkKitchen.Domain.Entities;
using DarkKitchen.IDataAccess;
namespace DarkKitchen.DataAccess;
public class AuditLogRepository(DarkKitchenContext context) : IAuditLogRepository
{
    private readonly DarkKitchenContext _context = context;
    public AuditLog Add(AuditLog auditLog)
    {
        _context.AuditLogs.Add(auditLog);
        _context.SaveChanges();
        return auditLog;
    }

    public IEnumerable<AuditLog> GetAll(DateTime dateFrom, DateTime dateTo, string entityName, int? entityId = null)
    {
        var query = _context.AuditLogs
            .Where(a => a.DateTime >= dateFrom
                && a.DateTime <= dateTo
                && a.EntityName == entityName);
        if(entityId.HasValue)
        {
            query = query.Where(a => a.EntityId == entityId.Value);
        }

        return query.ToList();
    }
}
