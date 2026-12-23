import { HttpClient } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { tap } from 'rxjs';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  refreshTokenExpiresAt: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5081/api';

  readonly isAuthenticated = signal(this.readAccessToken() !== null);

  login(request: LoginRequest) {
    return this.http.post<LoginResponse>(`${this.apiUrl}/auth/login`, request).pipe(
      tap((response) => {
        localStorage.setItem('taskflow.accessToken', response.accessToken);
        localStorage.setItem('taskflow.refreshToken', response.refreshToken);
        this.isAuthenticated.set(true);
      }),
    );
  }

  logout(): void {
    localStorage.removeItem('taskflow.accessToken');
    localStorage.removeItem('taskflow.refreshToken');
    this.isAuthenticated.set(false);
  }

  getAccessToken(): string | null {
    return this.readAccessToken();
  }

  private readAccessToken(): string | null {
    return localStorage.getItem('taskflow.accessToken');
  }
}
