import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ProductService } from '../../services/product.service';
import { Product } from '../../models/product.model';
import { AuthService } from '../../../auth/services/auth.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [RouterLink, FormsModule, CommonModule],
  templateUrl: './product-list.component.html',
})
export class ProductListComponent implements OnInit {
  products: Product[] = [];
  filterName = '';
  filterCommercialLine = '';
  filterCategory = '';

  constructor(
    private productService: ProductService,
    public authService: AuthService
  ) { }

  ngOnInit() {
    this.loadProducts();
  }

  loadProducts() {
    this.productService.getAll(
      this.filterName || undefined,
      this.filterCommercialLine || undefined,
      this.filterCategory ? [this.filterCategory] : undefined
    ).subscribe({
      next: (data) => this.products = data,
      error: () => this.products = []
    });
  }

  delete(id: number) {
    this.productService.delete(id).subscribe({
      next: () => this.loadProducts()
    });
  }

  hasValidPhoto(photos: string[]): boolean {
    return photos.some(p => p.startsWith('http'));
  }
}
