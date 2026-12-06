import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Product } from '../models/product.model';
import { ProductRequest } from '../models/product-request.model';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private apiUrl = `${environment.apiUrl}/api/products`;

  constructor(private http: HttpClient) { }

  getAll(name?: string, commercialLine?: string, categories?: string[]): Observable<Product[]> {
    let params = new HttpParams();
    if (name) params = params.set('name', name);
    if (commercialLine) params = params.set('commercialLine', commercialLine);
    if (categories && categories.length > 0) {
      categories.forEach(c => params = params.append('categories', c));
    }
    return this.http.get<Product[]>(this.apiUrl, { params });
  }

  create(product: ProductRequest): Observable<Product> {
    return this.http.post<Product>(this.apiUrl, product);
  }

  update(id: number, product: ProductRequest): Observable<Product> {
    return this.http.put<Product>(`${this.apiUrl}/${id}`, product);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  getById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.apiUrl}/${id}`);
  }
}
