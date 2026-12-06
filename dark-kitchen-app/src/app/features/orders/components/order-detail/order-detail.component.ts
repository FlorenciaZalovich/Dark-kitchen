import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { OrderService } from '../../services/order.service';
import { OrderDetail } from '../../models/order.model';

@Component({
  selector: 'app-order-detail',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './order-detail.component.html'
})
export class OrderDetailComponent implements OnInit {
  order = signal<OrderDetail | null>(null);
  loading = signal(false);
  error = signal<string | null>(null);

  constructor(
    private orderService: OrderService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.loading.set(true);
    this.orderService.getById(id).subscribe({
      next: (data) => { this.order.set(data); this.loading.set(false); },
      error: () => { this.error.set('No se pudo cargar el pedido'); this.loading.set(false); }
    });
  }

  goBack(): void {
    this.router.navigate(['/orders']);
  }

  statusLabel(status: string): string {
    const labels: Record<string, string> = {
      'Pending': 'Pendiente',
      'Prepared': 'Preparado',
      'Cancelled': 'Cancelado',
      'OnTheWay': 'En camino',
      'Delivered': 'Entregado',
      'NotDelivered': 'No entregado',
      'Delayed': 'Demorado'
    };
    return labels[status] ?? status;
  }
}
