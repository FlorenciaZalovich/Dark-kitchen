import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Order, OrderDetail, CreateOrderResponse } from '../models/order.model';
import { OrderRequest } from '../models/order-request.model';
import { OrderStatus } from '../models/order-status.enum';
import { TopProduct } from '../models/top-product.model';
import { SalesReport } from '../models/sales-report.model';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private readonly apiUrl = `${environment.apiUrl}/api/orders`;

  constructor(private http: HttpClient) { }

  getMyOrders(dateFrom?: string, dateTo?: string, status?: OrderStatus): Observable<Order[]> {
    let params = new HttpParams();
    if (dateFrom) params = params.set('dateFrom', dateFrom);
    if (dateTo) params = params.set('dateTo', dateTo);
    if (status) params = params.set('status', status);
    return this.http.get<Order[]>(`${this.apiUrl}/mine`, { params });
  }

  getTopProducts(dateFrom: string, dateTo: string): Observable<TopProduct[]> {
    const params = new HttpParams()
      .set('dateFrom', dateFrom)
      .set('dateTo', dateTo);
    return this.http.get<TopProduct[]>(`${this.apiUrl}/top-products`, { params });
  }

  getOrders(dateFrom: string, dateTo: string, status?: OrderStatus, address?: string): Observable<Order[]> {
    let params = new HttpParams()
      .set('dateFrom', dateFrom)
      .set('dateTo', dateTo);
    if (status) params = params.set('status', status);
    if (address) params = params.set('address', address);
    return this.http.get<Order[]>(this.apiUrl, { params });
  }

  getById(id: number): Observable<OrderDetail> {
    return this.http.get<OrderDetail>(`${this.apiUrl}/${id}`);
  }

  create(request: OrderRequest): Observable<CreateOrderResponse> {
    return this.http.post<CreateOrderResponse>(this.apiUrl, request);
  }

  updateStatus(id: number, status: OrderStatus): Observable<Order> {
    return this.http.put<Order>(`${this.apiUrl}/${id}/status`, { status });
  }

  markPrepared(id: number): Observable<Order> {
    return this.updateStatus(id, OrderStatus.Prepared);
  }

  markOnTheWay(id: number): Observable<Order> {
    return this.updateStatus(id, OrderStatus.OnTheWay);
  }

  markDelivered(id: number): Observable<Order> {
    return this.updateStatus(id, OrderStatus.Delivered);
  }

  markNotDelivered(id: number): Observable<Order> {
    return this.updateStatus(id, OrderStatus.NotDelivered);
  }

  markDelayed(id: number): Observable<Order> {
    return this.updateStatus(id, OrderStatus.Delayed);
  }

  cancel(id: number): Observable<Order> {
    return this.updateStatus(id, OrderStatus.Cancelled);
  }

 getSalesReport(dateFrom: string, dateTo: string): Observable<SalesReport> {
    const params = new HttpParams()
      .set('dateFrom', dateFrom)
      .set('dateTo', dateTo);
    return this.http.get<SalesReport>(`${this.apiUrl}/sales-by-date`, { params });
  }
}
