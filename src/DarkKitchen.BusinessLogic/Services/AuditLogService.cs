using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using DarkKitchen.IDataAccess;
namespace DarkKitchen.BusinessLogic.Services;
public class AuditLogService(IAuditLogRepository repository) : IAuditLogService
{
    private readonly IAuditLogRepository _repository = repository;
    public void Log(string entityName, int entityId, string description, string responsibleUser)
    {
        var auditLog = new AuditLog
        {
            EntityName = entityName,
            EntityId = entityId,
            Description = description,
            ResponsibleUser = responsibleUser,
            DateTime = DateTime.Now
        };
        _repository.Add(auditLog);
    }

    public IEnumerable<AuditLog> GetAll(DateTime dateFrom, DateTime dateTo, string entityName, int? entityId = null)
    {
        if(dateFrom >= dateTo)
        {
            throw new ArgumentException("DateFrom must be less than DateTo.");
        }

        return _repository.GetAll(dateFrom, dateTo, entityName, entityId);
    }
}
