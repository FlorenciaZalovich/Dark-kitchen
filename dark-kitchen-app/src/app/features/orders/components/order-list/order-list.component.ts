import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { OrderService } from '../../services/order.service';
import { DispatcherOrderProduct, Order, OrderProduct } from '../../models/order.model';
import { OrderStatus } from '../../models/order-status.enum';
import { AuthService } from '../../../auth/services/auth.service';
import { Observable } from 'rxjs';
import { translateError } from '../../../../shared/utils/error-translation.util';

@Component({
  selector: 'app-order-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './order-list.component.html'
})
export class OrderListComponent implements OnInit {
  orders = signal<Order[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);

  dateFrom = '';
  dateTo = '';
  statusFilter: OrderStatus | '' = '';
  addressFilter = '';

  readonly statusOptions = Object.values(OrderStatus);
  readonly OrderStatus = OrderStatus;

  constructor(
    private orderService: OrderService,
    private authService: AuthService,
    private router: Router
  ) { }

  get role(): string {
    return this.authService.getRole() ?? '';
  }

  get isClient(): boolean { return this.role === 'Client'; }
  get isAdmin(): boolean { return this.role === 'Admin'; }
  get isDispatcher(): boolean { return this.role === 'Dispatcher'; }

  ngOnInit(): void {
    if (this.isClient) this.loadMyOrders();
  }

  loadMyOrders(): void {
    this.loading.set(true);
    this.error.set(null);
    this.orderService.getMyOrders(
      this.dateFrom ? `${this.dateFrom}T00:00:00` : undefined,
      this.dateTo ? `${this.dateTo}T23:59:59` : undefined,
      this.statusFilter || undefined
    ).subscribe({
      next: (data) => { this.orders.set(data); this.loading.set(false); },
      error: () => { this.error.set('Error al cargar pedidos'); this.loading.set(false); }
    });
  }

  search(): void {
    if (!this.dateFrom || !this.dateTo) {
      this.error.set('Las fechas son obligatorias');
      return;
    }
    this.error.set(null);
    this.loading.set(true);
    this.orderService.getOrders(
      `${this.dateFrom}T00:00:00`,
      `${this.dateTo}T23:59:59`,
      this.statusFilter || undefined,
      this.addressFilter || undefined
    ).subscribe({
      next: (data) => { this.orders.set(data); this.loading.set(false); },
      error: () => { this.error.set('Error al cargar pedidos'); this.loading.set(false); }
    });
  }

  private getStatusCall(id: number, action: string): Observable<Order> {
    switch (action) {
      case 'prepare': return this.orderService.markPrepared(id);
      case 'on-the-way': return this.orderService.markOnTheWay(id);
      case 'deliver': return this.orderService.markDelivered(id);
      case 'not-delivered': return this.orderService.markNotDelivered(id);
      case 'delay': return this.orderService.markDelayed(id);
      case 'cancel': return this.orderService.cancel(id);
      default: return this.orderService.markPrepared(id);
    }
  }
  viewDetail(id: number): void {
    this.router.navigate(['/orders', id]);
  }

  updateStatus(orderNumber: number, action: string): void {
    this.error.set(null);
    this.getStatusCall(orderNumber, action).subscribe({
      next: () => {
        if (this.isClient) {
          this.loadMyOrders();
        } else if (this.dateFrom && this.dateTo) {
          this.search();
        }
      },
      error: (err) => this.error.set(translateError(err.error?.message, 'Error al actualizar estado'))
    });
  }
  clearAndLoad(): void {
    this.dateFrom = '';
    this.dateTo = '';
    this.statusFilter = '';
    this.loadMyOrders();
  }
  newOrder(): void {
    this.router.navigate(['/orders/new']);
  }

  statusLabel(status: OrderStatus): string {
    const labels: Record<OrderStatus, string> = {
      [OrderStatus.Pending]: 'Pendiente',
      [OrderStatus.Prepared]: 'Preparado',
      [OrderStatus.Cancelled]: 'Cancelado',
      [OrderStatus.OnTheWay]: 'En camino',
      [OrderStatus.Delivered]: 'Entregado',
      [OrderStatus.NotDelivered]: 'No entregado',
      [OrderStatus.Delayed]: 'Demorado'
    };
    return labels[status] ?? status;
  }

  badgeClass(status: OrderStatus): string {
    const map: Record<OrderStatus, string> = {
      [OrderStatus.Pending]: 'bg-warning text-dark',
      [OrderStatus.Prepared]: 'bg-info text-dark',
      [OrderStatus.Cancelled]: 'bg-danger',
      [OrderStatus.OnTheWay]: 'bg-primary',
      [OrderStatus.Delivered]: 'bg-success',
      [OrderStatus.NotDelivered]: 'bg-secondary',
      [OrderStatus.Delayed]: 'bg-warning text-dark'
    };
    return map[status] ?? 'bg-light text-dark';
  }
  getProductName(p: OrderProduct | DispatcherOrderProduct): string {
    if ('productName' in p) return p.productName;
    return p.name;
  }
}
