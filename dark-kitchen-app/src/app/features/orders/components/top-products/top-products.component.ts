import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OrderService } from '../../services/order.service';
import { TopProduct } from '../../models/top-product.model';

@Component({
  selector: 'app-top-products',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './top-products.component.html'
})
export class TopProductsComponent {
  products = signal<TopProduct[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);

  dateFrom = '';
  dateTo = '';

  constructor(private orderService: OrderService) { }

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
    this.orderService.getTopProducts(
      `${this.dateFrom}T00:00:00`,
      `${this.dateTo}T23:59:59`
    ).subscribe({
      next: (data) => { this.products.set(data); this.loading.set(false); },
      error: () => { this.error.set('Error al cargar productos'); this.loading.set(false); }
    });
  }

  hasValidPhoto(photos: string[]): boolean {
    return photos.some(p => p.startsWith('http'));
  }
}
