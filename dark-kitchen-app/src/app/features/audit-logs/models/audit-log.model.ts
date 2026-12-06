export interface AuditLog {
  id: number;
  dateTime: string;
  entityName: string;
  entityId: number;
  description: string;
  responsibleUser: string;
}