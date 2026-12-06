import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { ProductService } from '../../services/product.service';
import { ProductRequest } from '../../models/product-request.model';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../../environments/environment';
import { translateError } from '../../../../shared/utils/error-translation.util';

@Component({
  selector: 'app-product-form',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './product-form.component.html',
})
export class ProductFormComponent implements OnInit {
  isEdit = false;
  productId = 0;
  errorMessage = '';
  uploadingIndex: number | null = null;

  product: ProductRequest = {
    code: '',
    name: '',
    description: '',
    price: 0,
    commercialLine: '',
    category: '',
    photos: [''],
    isActive: true
  };

  readonly commercialLines = ['MinutasClasicas', 'ComboBurgers', 'Desayunos'];
  readonly categories = ['Fritos', 'Pastas', 'Parrilla'];

  constructor(
    private productService: ProductService,
    private router: Router,
    private route: ActivatedRoute,
    private http: HttpClient
  ) { }

  ngOnInit() {
    this.productId = Number(this.route.snapshot.paramMap.get('id'));
    this.isEdit = !!this.productId;
    if (this.isEdit) {
      this.productService.getAll().subscribe({
        next: (data) => {
          const found = data.find(p => p.id === this.productId);
          if (found) {
            this.product = {
              code: found.code,
              name: found.name,
              description: found.description,
              price: found.price,
              commercialLine: found.commercialLine,
              category: found.category,
              photos: found.photos.length > 0 ? found.photos : [''],
              isActive: found.isActive
            };
          } else {
            this.router.navigate(['/products']);
          }
        },
        error: () => this.router.navigate(['/products'])
      });
    }
  }

  addPhoto() {
    if (this.product.photos.length < 3) {
      this.product.photos.push('');
    }
  }

  removePhoto(index: number) {
    const url = this.product.photos[index];
    this.product.photos.splice(index, 1);
    if (url && url.includes('/uploads/')) {
      const fileName = url.split('/uploads/').pop()!;
      this.http.delete(`${environment.apiUrl}/api/files/${fileName}`).subscribe();
    }
  }

  onFileSelected(event: Event, index: number) {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;

    const file = input.files[0];
    if (!file.name.toLowerCase().endsWith('.jpg') && !file.name.toLowerCase().endsWith('.jpeg')) {
      this.errorMessage = 'El archivo debe ser formato JPG.';
      return;
    }
    if (file.size > 500 * 1024) {
      this.errorMessage = 'El archivo no puede superar los 500KB.';
      return;
    }

    this.uploadingIndex = index;
    this.errorMessage = '';

    const formData = new FormData();
    formData.append('file', file);

    this.http.post<{ url: string }>(`${environment.apiUrl}/api/files/upload`, formData).subscribe({
      next: (response) => {
        this.product.photos[index] = response.url;
        this.uploadingIndex = null;
      },
      error: () => {
        this.errorMessage = 'Error al subir la imagen.';
        this.uploadingIndex = null;
      }
    });
  }

  onSubmit() {
    if (this.product.price <= 0) {
      this.errorMessage = 'El precio debe ser mayor a 0.';
      return;
    }
    const validPhotos = this.product.photos.filter(p => p.trim() !== '');
    if (validPhotos.length === 0) {
      this.errorMessage = 'Agregá al menos una foto.';
      return;
    }
    const payload = { ...this.product, photos: validPhotos };

    if (this.isEdit) {
      this.productService.update(this.productId, payload).subscribe({
        next: () => this.router.navigate(['/products']),
        error: (err) => this.errorMessage = translateError(err.error?.message, 'Error al actualizar el producto.')
      });
    } else {
      this.productService.create(payload).subscribe({
        next: () => this.router.navigate(['/products']),
        error: (err) => this.errorMessage = translateError(err.error?.message, 'Error al crear el producto.')
      });
    }
  }
}
