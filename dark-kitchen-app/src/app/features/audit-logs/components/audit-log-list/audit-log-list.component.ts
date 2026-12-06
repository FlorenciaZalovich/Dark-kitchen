import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuditLogService } from '../../services/audit-log.service';
import { AuditLog } from '../../models/audit-log.model';

@Component({
  selector: 'app-audit-log-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './audit-log-list.component.html',
})
export class AuditLogListComponent {
  logs = signal<AuditLog[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);

  dateFrom = '';
  dateTo = '';
  entityName = '';
  entityId: number | undefined = undefined;
  readonly entityOptions = [
    { value: 'Product', label: 'Producto' },
    { value: 'Promotion', label: 'Promoción' }
  ];

  translateEntityName(name: string): string {
    const map: Record<string, string> = { Product: 'Producto', Promotion: 'Promoción' };
    return map[name] ?? name;
  }
  constructor(private auditLogService: AuditLogService) { }

  search(): void {
    if (!this.dateFrom || !this.dateTo || !this.entityName) {
      this.error.set('Todos los filtros son obligatorios');
      return;
    }
    if (new Date(this.dateFrom) >= new Date(this.dateTo)) {
      this.error.set('La fecha desde debe ser menor que la fecha hasta');
      return;
    }
    this.loading.set(true);
    this.error.set(null);
    this.auditLogService.getAll(
      this.dateFrom,
      this.dateTo,
      this.entityName,
      this.entityId || undefined
    ).subscribe({
      next: (data) => { this.logs.set(data); this.loading.set(false); },
      error: () => { this.error.set('Error al cargar registros'); this.loading.set(false); }
    });
  }

  translateDescription(description: string): string {
    const translations: Record<string, string> = {
      'Product created': 'Producto creado',
      'Product updated': 'Producto actualizado',
      'Product deleted': 'Producto eliminado',
      'Promotion created': 'Promoción creada',
      'Promotion updated': 'Promoción actualizada',
      'Promotion deleted': 'Promoción eliminada'
    };
    return translations[description] ?? description;
  }
}
