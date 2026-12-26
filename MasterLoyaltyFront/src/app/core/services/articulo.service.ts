import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  Articulo, CreateArticulo, UpdateArticulo, ArticuloConTiendas
} from '../models/models';

@Injectable({ providedIn: 'root' })
export class ArticuloService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/Articulo`;

  getAll(): Observable<Articulo[]> {
    return this.http.get<Articulo[]>(this.base);
  }

  getById(id: number): Observable<Articulo> {
    return this.http.get<Articulo>(`${this.base}/${id}`);
  }

  getWithTiendas(id: number): Observable<ArticuloConTiendas> {
    return this.http.get<ArticuloConTiendas>(`${this.base}/${id}/tiendas`);
  }

  create(dto: CreateArticulo): Observable<Articulo> {
    return this.http.post<Articulo>(this.base, dto);
  }

  update(id: number, dto: UpdateArticulo): Observable<Articulo> {
    return this.http.put<Articulo>(`${this.base}/${id}`, dto);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}