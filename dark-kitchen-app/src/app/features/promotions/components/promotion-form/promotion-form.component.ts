import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { PromotionService } from '../../services/promotion.service';
import { Product } from '../../../products/models/product.model';
import { PromotionRequest } from '../../models/promotion-request.model';
import { ProductService } from '../../../products/services/product.service';
import { translateError } from '../../../../shared/utils/error-translation.util';

@Component({
  selector: 'app-promotion-form',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './promotion-form.component.html',
})
export class PromotionFormComponent implements OnInit {
  isEdit: boolean = false;
  promotionId: number = 0;
  errorMessage: string = '';
  availableProducts: Product[] = [];
  originalProductIds: number[] = [];

  promotion: PromotionRequest = {
    name: '',
    dateFrom: '',
    dateTo: '',
    discountPercentage: 0,
    productIds: []
  };

  constructor(
    private promotionService: PromotionService,
    private productService: ProductService,
    private router: Router,
    private route: ActivatedRoute
  ) { }

  ngOnInit() {
    this.productService.getAll().subscribe({
  next: (data: Product[]) => this.availableProducts = data,
  error: () => this.errorMessage = 'Error al cargar los productos.'
});

    this.promotionId = Number(this.route.snapshot.paramMap.get('id'));
    this.isEdit = !!this.promotionId;

    if (this.isEdit) {
      this.promotionService.getById(this.promotionId).subscribe({
        next: (data) => {
          this.originalProductIds = data.products.map(p => Number(p.id));
          this.promotion = {
            name: data.name,
            dateFrom: data.dateFrom.split('T')[0],
            dateTo: data.dateTo.split('T')[0],
            discountPercentage: data.discountPercentage,
            productIds: data.products.map(p => Number(p.id))
          };
        },
        error: () => this.router.navigate(['/promotions'])
      });
    }
  }

  isProductSelected(productId: number): boolean {
    return this.promotion.productIds.includes(productId);
  }

  toggleProduct(productId: number) {
    const index = this.promotion.productIds.indexOf(productId);
    if (index === -1) {
      this.promotion.productIds.push(productId);
    } else {
      this.promotion.productIds.splice(index, 1);
    }
  }

  onSubmit() {
    if (new Date(this.promotion.dateFrom) >= new Date(this.promotion.dateTo)) {
      this.errorMessage = 'La fecha de inicio debe ser anterior a la fecha de fin.';
      return;
    }
    if (this.promotion.discountPercentage <= 0) {
      this.errorMessage = 'El descuento debe ser mayor a 0.';
      return;
    }
    if (this.promotion.productIds.length === 0) {
      this.errorMessage = 'Seleccioná al menos un producto.';
      return;
    }
    const promotionToSend = {
      name: this.promotion.name,
      dateFrom: new Date(this.promotion.dateFrom).toISOString(),
      dateTo: new Date(this.promotion.dateTo).toISOString(),
      discountPercentage: this.promotion.discountPercentage,
      productIds: this.promotion.productIds.filter(id => id !== null && id !== 0)
    };

    if (this.isEdit) {
      this.promotionService.update(this.promotionId, promotionToSend).subscribe({
        next: () => this.router.navigate(['/promotions']),
        error: (err) => this.errorMessage = translateError(err.error?.message, 'Error al actualizar la promoción.')
      });
    } else {
      this.promotionService.create(promotionToSend).subscribe({
        next: () => this.router.navigate(['/promotions']),
        error: (err) => this.errorMessage = translateError(err.error?.message, 'Error al crear la promoción.')
      });
    }
  }
}
