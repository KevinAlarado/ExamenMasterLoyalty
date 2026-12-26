import { Injectable, inject  } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoginRequest, LoginResponse, RegisterRequest  } from '../models/models';
import { CarritoService } from './carrito.service';

const TOKEN_KEY = 'ml_token';
const USER_KEY = 'ml_user';

@Injectable({ providedIn: 'root' })
export class AuthService {

  private readonly carrito = inject(CarritoService);
  private readonly _user$ = new BehaviorSubject<LoginResponse | null>(this.loadUser());
  readonly user$ = this._user$.asObservable();

  constructor(private http: HttpClient) {}

  get isLoggedIn(): boolean {
    return !!this.getToken();
  }

  get currentUser(): LoginResponse | null {
    return this._user$.value;
  }

  getToken(): string | null {
    return localStorage.getItem(TOKEN_KEY);
  }

  login(req: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${environment.apiUrl}/Auth/login`, req)
      .pipe(tap(res => {
        localStorage.setItem(TOKEN_KEY, res.token);
        localStorage.setItem(USER_KEY, JSON.stringify(res));
        this._user$.next(res);

        this.carrito.load().subscribe({
          error: err => console.warn('No se pudo cargar el carrito al iniciar sesión', err)
        });
      }));
  }

  logout(): void {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    this._user$.next(null);
  }

  private loadUser(): LoginResponse | null {
    const raw = localStorage.getItem(USER_KEY);
    return raw ? JSON.parse(raw) : null;
  }

  register(req: RegisterRequest): Observable<LoginResponse> {
  return this.http.post<LoginResponse>(`${environment.apiUrl}/Auth/register`, req)
    .pipe(tap(res => {
      localStorage.setItem(TOKEN_KEY, res.token);
      localStorage.setItem(USER_KEY, JSON.stringify(res));
      this._user$.next(res);

      this.carrito.load().subscribe({
        error: err => console.warn('No se pudo cargar el carrito tras registro', err)
      });
    }));
}
}