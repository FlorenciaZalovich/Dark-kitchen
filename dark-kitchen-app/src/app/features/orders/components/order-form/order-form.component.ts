import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { OrderService } from '../../services/order.service';
import { OrderRequest, OrderProductRequest } from '../../models/order-request.model';
import { CreateOrderResponse } from '../../models/order.model';
import { ProductService } from '../../../products/services/product.service';
import { DeliveryTypeService } from '../../../delivery-types/services/delivery-type.service';
import { Product } from '../../../products/models/product.model';
import { DeliveryType } from '../../../delivery-types/models/delivery-type.model';
import { translateError } from '../../../../shared/utils/error-translation.util';

@Component({
  selector: 'app-order-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './order-form.component.html'
})
export class OrderFormComponent implements OnInit {
  products = signal<Product[]>([]);
  deliveryTypes = signal<DeliveryType[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  orderCreated = signal<CreateOrderResponse | null>(null);

  request: OrderRequest = {
    deliveryTypeId: 0,
    address: { street: '', doorNumber: '', apartment: '' },
    products: []
  };

  selectedProductId = 0;
  selectedQuantity = 1;

  constructor(
    private orderService: OrderService,
    private productService: ProductService,
    private deliveryTypeService: DeliveryTypeService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.productService.getAll().subscribe({
      next: (data) => this.products.set(data.filter(p => p.isActive)),
      error: () => this.error.set('Error al cargar productos')
    });
    this.deliveryTypeService.getAll().subscribe({
      next: (data) => this.deliveryTypes.set(data),
      error: () => this.error.set('Error al cargar tipos de entrega')
    });
  }

  addProduct(): void {
    const productId = Number(this.selectedProductId);
    if (!productId || this.selectedQuantity < 1) return;
    const existing = this.request.products.find(p => p.productId === productId);
    if (existing) {
      existing.quantity += this.selectedQuantity;
    } else {
      const newProduct: OrderProductRequest = { productId, quantity: this.selectedQuantity };
      this.request.products.push(newProduct);
    }
    this.selectedProductId = 0;
    this.selectedQuantity = 1;
  }

  removeProduct(productId: number): void {
    this.request.products = this.request.products.filter(p => p.productId !== productId);
  }

  productName(id: number): string {
    return this.products().find(p => p.id === id)?.name ?? String(id);
  }

  productPrice(id: number): number {
    return this.products().find(p => p.id === id)?.price ?? 0;
  }

  subtotal(): number {
    return this.request.products.reduce((acc, p) => acc + this.productPrice(p.productId) * p.quantity, 0);
  }

  deliveryTypeName(): string {
    return this.deliveryTypes().find(dt => dt.id === Number(this.request.deliveryTypeId))?.name ?? '';
  }

  deliveryTypeCost(): number {
    return this.deliveryTypes().find(dt => dt.id === Number(this.request.deliveryTypeId))?.cost ?? 0;
  }

  estimatedTotal(): number {
    return this.subtotal() + this.deliveryTypeCost();
  }

  submit(): void {
    if (!this.request.deliveryTypeId || !this.request.address.street.trim() || !this.request.address.doorNumber.trim()) {
      this.error.set('Completá los campos obligatorios');
      return;
    }
    if (this.request.products.length === 0) {
      this.error.set('Agregá al menos un producto');
      return;
    }
    this.loading.set(true);
    this.error.set(null);
    const payload: OrderRequest = {
      deliveryTypeId: Number(this.request.deliveryTypeId),
      address: {
        street: this.request.address.street.trim(),
        doorNumber: this.request.address.doorNumber.trim(),
        apartment: this.request.address.apartment.trim()
      },
      products: this.request.products
    };
    this.orderService.create(payload).subscribe({
      next: (order) => { this.orderCreated.set(order); this.loading.set(false); },
      error: (err) => {
        this.error.set(translateError(err.error?.message, 'Error al crear el pedido'));
        this.loading.set(false);
      }
    });
  }

  goToOrders(): void { this.router.navigate(['/orders']); }
  cancel(): void { this.router.navigate(['/orders']); }
}
