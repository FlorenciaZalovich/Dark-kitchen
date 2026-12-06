import { Component, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { PromotionService } from '../../services/promotion.service';
import { Promotion } from '../../models/promotion.model';
import { DatePipe, CommonModule } from '@angular/common';
import { ProductService } from '../../../products/services/product.service';
import { Product } from '../../../products/models/product.model';
import { AuthService } from '../../../auth/services/auth.service';

@Component({
  selector: 'app-promotion-list',
  standalone: true,
  imports: [RouterLink, FormsModule, DatePipe, CommonModule],
  templateUrl: './promotion-list.component.html',
})
export class PromotionListComponent implements OnInit {
  promotions: Promotion[] = [];
  products: Product[] = [];
  filterDate: string = new Date().toISOString().split('T')[0];
  filterCommercialLine = '';
  filterProductId = 0;

  constructor(
    private promotionService: PromotionService,
    private productService: ProductService,
    public authService: AuthService
  ) { }

  ngOnInit() {
    this.loadProducts();
    this.loadPromotions();
  }

  loadProducts() {
    this.productService.getAll().subscribe({
      next: (data) => this.products = data,
      error: () => this.products = []
    });
  }

  loadPromotions() {
    this.promotionService.getActive(
      this.filterDate || undefined,
      this.filterCommercialLine || undefined,
      this.filterProductId > 0 ? this.filterProductId : undefined
    ).subscribe({
      next: (data) => this.promotions = data,
      error: () => this.promotions = []
    });
  }

  delete(id: number) {
    this.promotionService.delete(id).subscribe({
      next: () => this.loadPromotions()
    });
  }
}
