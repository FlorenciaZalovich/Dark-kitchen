import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuditLog } from '../models/audit-log.model';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AuditLogService {
  private readonly apiUrl = `${environment.apiUrl}/api/audit-logs`;

  constructor(private http: HttpClient) { }

  getAll(dateFrom: string, dateTo: string, entityName: string, entityId?: number): Observable<AuditLog[]> {
    let params = new HttpParams()
      .set('dateFrom', dateFrom)
      .set('dateTo', dateTo)
      .set('entityName', entityName);
    if (entityId) params = params.set('entityId', entityId.toString());
    return this.http.get<AuditLog[]>(this.apiUrl, { params });
  }
}
