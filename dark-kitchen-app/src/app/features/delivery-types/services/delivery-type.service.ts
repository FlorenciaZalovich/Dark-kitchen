import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { DeliveryType } from '../models/delivery-type.model';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class DeliveryTypeService {
  private readonly apiUrl = `${environment.apiUrl}/api/delivery-types`;

  constructor(private http: HttpClient) { }

  getAll(): Observable<DeliveryType[]> {
    return this.http.get<DeliveryType[]>(this.apiUrl);
  }

  create(deliveryType: DeliveryType): Observable<DeliveryType> {
    return this.http.post<DeliveryType>(this.apiUrl, deliveryType);
  }

  update(id: number, deliveryType: DeliveryType): Observable<DeliveryType> {
    return this.http.put<DeliveryType>(`${this.apiUrl}/${id}`, deliveryType);
  }

  getById(id: number): Observable<DeliveryType> {
    return this.http.get<DeliveryType>(`${this.apiUrl}/${id}`);
  }
}
