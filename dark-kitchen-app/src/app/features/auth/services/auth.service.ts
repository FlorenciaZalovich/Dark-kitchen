import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { LoginRequest } from '../models/login-request.model';
import { LoginResponse } from '../models/login-response.model';
import { RegisterRequest } from '../models/register-request.model';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = `${environment.apiUrl}/api/auth`;
  isLoggedIn = signal<boolean>(this.hasToken());
  userRole = signal<string>(this.getRole());

  constructor(private http: HttpClient, private router: Router) { }

  login(request: LoginRequest) {
    return this.http.post<LoginResponse>(`${this.apiUrl}/login`, request);
  }

  saveSession(response: LoginResponse) {
    localStorage.setItem('token', response.token);
    localStorage.setItem('role', response.role);
    this.isLoggedIn.set(true);
    this.userRole.set(response.role);
  }

  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('role');
    this.isLoggedIn.set(false);
    this.userRole.set('');
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  getRole(): string {
    return localStorage.getItem('role') ?? '';
  }

  getUserId(): number {
    const token = this.getToken();
    if (!token) return 0;
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return Number(payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier']);
    } catch {
      return 0;
    }
  }

  private hasToken(): boolean {
    return !!localStorage.getItem('token');
  }

  register(request: RegisterRequest) {
  return this.http.post(`${environment.apiUrl}/api/users/register`, request);
}
}
