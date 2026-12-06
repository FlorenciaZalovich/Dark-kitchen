import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OrderService } from '../../services/order.service';
import { SalesReport } from '../../models/sales-report.model';
import { ButtonComponent } from '../../../../shared/components/button/button.component';

@Component({
  selector: 'app-sales-report',
  standalone: true,
  imports: [CommonModule, FormsModule, ButtonComponent],
  templateUrl: './sales-report.component.html'
})
export class SalesReportComponent {
  report = signal<SalesReport | null>(null);
  loading = signal(false);
  error = signal<string | null>(null);

  dateFrom = '';
  dateTo = '';

  constructor(private orderService: OrderService) {}

  search(): void {
    if (!this.dateFrom || !this.dateTo) {
      this.error.set('Las fechas son obligatorias');
      return;
    }
    if (new Date(this.dateFrom) >= new Date(this.dateTo)) {
      this.error.set('La fecha desde debe ser menor que la fecha hasta');
      return;
    }
    this.loading.set(true);
    this.error.set(null);
    this.orderService.getSalesReport(this.dateFrom, this.dateTo).subscribe({
      next: (data) => { this.report.set(data); this.loading.set(false); },
      error: () => { this.error.set('Error al cargar el reporte'); this.loading.set(false); }
    });
  }
}
