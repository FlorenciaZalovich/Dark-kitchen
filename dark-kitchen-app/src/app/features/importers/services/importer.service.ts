import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Importer } from '../models/importer.model';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ImporterService {
  private readonly apiUrl = `${environment.apiUrl}/api/importers`;

  constructor(private http: HttpClient) { }

  getImporters(): Observable<Importer[]> {
    return this.http.get<Importer[]>(this.apiUrl);
  }

  importProducts(importerName: string, file: File): Observable<{ imported: number }> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<{ imported: number }>(`${this.apiUrl}/${importerName}`, formData);
  }
}
