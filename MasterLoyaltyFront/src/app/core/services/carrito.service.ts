import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Carrito, HistorialCompra, CompraResult   } from '../models/models';

@Injectable({ providedIn: 'root' })
export class CarritoService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/Carrito`;

  private readonly _carrito$ = new BehaviorSubject<Carrito | null>(null);
  readonly carrito$ = this._carrito$.asObservable();

  get count$(): Observable<number> {
    return new Observable<number>(sub => {
      this._carrito$.subscribe(c => sub.next(c?.totalUnidades ?? 0));
    });
  }

  load(): Observable<Carrito> {
    return this.http.get<Carrito>(this.base).pipe(tap(c => this._carrito$.next(c)));
  }

  add(articuloId: number, cantidad = 1): Observable<Carrito> {
    return this.http.post<Carrito>(`${this.base}/items`, { articuloId, cantidad })
      .pipe(tap(c => this._carrito$.next(c)));
  }

  update(articuloId: number, cantidad: number): Observable<Carrito> {
    return this.http.put<Carrito>(`${this.base}/items/${articuloId}`, { cantidad })
      .pipe(tap(c => this._carrito$.next(c)));
  }

  remove(articuloId: number): Observable<Carrito> {
    return this.http.delete<Carrito>(`${this.base}/items/${articuloId}`)
      .pipe(tap(c => this._carrito$.next(c)));
  }

  clear(): Observable<Carrito> {
    return this.http.delete<Carrito>(this.base)
      .pipe(tap(c => this._carrito$.next(c)));
  }

  reset(): void {
    this._carrito$.next(null);
  }

  checkout(): Observable<CompraResult> {
  return this.http.post<CompraResult>(`${this.base}/checkout`, {})
    .pipe(tap(() => {
      // El carrito queda vacío
      this._carrito$.next({ clienteId: 0, items: [], total: 0, totalUnidades: 0 });
    }));
  }

  historial(): Observable<HistorialCompra[]> {
    return this.http.get<HistorialCompra[]>(`${this.base}/historial`);
  }

}