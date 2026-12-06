import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { DeliveryTypeService } from '../../services/delivery-type.service';
import { DeliveryType } from '../../models/delivery-type.model';
import { translateError } from '../../../../shared/utils/error-translation.util';

@Component({
  selector: 'app-delivery-type-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './delivery-type-form.component.html'
})
export class DeliveryTypeFormComponent implements OnInit {
  loading = signal(false);
  error = signal<string | null>(null);
  isEdit = false;
  id = 0;

  deliveryType: DeliveryType = {
    id: 0,
    name: '',
    cost: 0
  };

  constructor(
    private deliveryTypeService: DeliveryTypeService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.isEdit = true;
      this.id = Number(idParam);
      this.loading.set(true);
      this.deliveryTypeService.getAll().subscribe({
        next: (data) => {
          const found = data.find(dt => dt.id === this.id);
          if (found) {
            this.deliveryType = found;
          } else {
            this.error.set('Tipo de envío no encontrado');
          }
          this.loading.set(false);
        },
        error: () => { this.error.set('Error al cargar tipo de envío'); this.loading.set(false); }
      });
    }
  }

  submit(): void {
    if (!this.deliveryType.name.trim() || this.deliveryType.cost < 0) {
      this.error.set('Completá los campos obligatorios');
      return;
    }
    this.loading.set(true);
    this.error.set(null);
    const call = this.isEdit
      ? this.deliveryTypeService.update(this.id, this.deliveryType)
      : this.deliveryTypeService.create(this.deliveryType);
    call.subscribe({
      next: () => this.router.navigate(['/delivery-types']),
      error: (err) => {
        this.error.set(translateError(err.error?.message, 'Error al guardar'));
        this.loading.set(false);
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/delivery-types']);
  }
}
