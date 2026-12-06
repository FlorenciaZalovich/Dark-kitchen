namespace DarkKitchen.Domain.Entities;

public class AuditLog
{
    public int Id { get; set; }
    public DateTime DateTime { get; set; } = DateTime.Now;
    public string EntityName { get; set; } = null!;
    public int EntityId { get; set; }
    public string Description { get; set; } = null!;
    public string ResponsibleUser { get; set; } = null!;
}
