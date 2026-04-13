import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { Observable } from 'rxjs';
import { environment } from '@environments/environment';
import { StorageService } from './storage.service';
import {
  AuthResponse, LoginRequest, RegisterRequest, UserRole
} from '@shared/models/models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly _currentUser = signal<AuthResponse | null>(null);

  // Public read-only signals — components subscribe to these
  readonly currentUser  = this._currentUser.asReadonly();
  readonly isLoggedIn   = computed(() => !!this._currentUser());
  readonly isProvider   = computed(() => this._currentUser()?.role === UserRole.Provider);
  readonly isClient     = computed(() => this._currentUser()?.role === UserRole.Client);
  readonly isAdmin      = computed(() => this._currentUser()?.role === UserRole.Admin);

  constructor(
    private http:    HttpClient,
    private router:  Router,
    private storage: StorageService
  ) {
    // Restore session from localStorage on app startup
    const saved = this.storage.getUser<AuthResponse>();
    if (saved) this._currentUser.set(saved);
  }

  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${environment.apiUrl}/auth/register`, request)
      .pipe(tap(res => this.persistSession(res)));
  }

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${environment.apiUrl}/auth/login`, request)
      .pipe(tap(res => this.persistSession(res)));
  }

  logout(): void {
    this._currentUser.set(null);
    this.storage.clear();
    this.router.navigate(['/']);
  }

  private persistSession(res: AuthResponse): void {
    this.storage.setToken(res.token);
    this.storage.setUser(res);
    this._currentUser.set(res);
  }
}
