import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Promotion } from '../models/promotion.model';
import { PromotionRequest } from '../models/promotion-request.model';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PromotionService {
  private apiUrl = `${environment.apiUrl}/api/promotions`;

  constructor(private http: HttpClient) { }

  getActive(date?: string, commercialLine?: string, productId?: number): Observable<Promotion[]> {
    let params = new HttpParams();
    if (date) params = params.set('date', date);
    if (commercialLine) params = params.set('commercialLine', commercialLine);
    if (productId) params = params.set('productId', productId.toString());
    return this.http.get<Promotion[]>(this.apiUrl, { params });
  }

  getById(id: number): Observable<Promotion> {
    return this.http.get<Promotion>(`${this.apiUrl}/${id}`);
  }

  create(promotion: PromotionRequest): Observable<Promotion> {
    return this.http.post<Promotion>(this.apiUrl, promotion);
  }

  update(id: number, promotion: PromotionRequest): Observable<Promotion> {
    return this.http.put<Promotion>(`${this.apiUrl}/${id}`, promotion);
  }

  addProduct(promotionId: number, productId: number): Observable<Promotion> {
    return this.http.post<Promotion>(`${this.apiUrl}/${promotionId}/products/${productId}`, {});
  }

  removeProduct(promotionId: number, productId: number): Observable<Promotion> {
    return this.http.delete<Promotion>(`${this.apiUrl}/${promotionId}/products/${productId}`);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
