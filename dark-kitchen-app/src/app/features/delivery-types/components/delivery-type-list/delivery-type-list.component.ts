import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { DeliveryTypeService } from '../../services/delivery-type.service';
import { DeliveryType } from '../../models/delivery-type.model';

@Component({
  selector: 'app-delivery-type-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './delivery-type-list.component.html'
})
export class DeliveryTypeListComponent implements OnInit {
  deliveryTypes = signal<DeliveryType[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);

  constructor(
    private deliveryTypeService: DeliveryTypeService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.deliveryTypeService.getAll().subscribe({
      next: (data) => { this.deliveryTypes.set(data); this.loading.set(false); },
      error: () => { this.error.set('Error al cargar tipos de envío'); this.loading.set(false); }
    });
  }

  new(): void {
    this.router.navigate(['/delivery-types/new']);
  }

  edit(id: number): void {
    this.router.navigate(['/delivery-types', id, 'edit']);
  }
}
