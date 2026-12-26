import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Tienda, CreateTienda } from '../models/models';

@Injectable({ providedIn: 'root' })
export class TiendaService {
  private readonly base = `${environment.apiUrl}/Tienda`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Tienda[]> {
    return this.http.get<Tienda[]>(this.base);
  }

  getById(id: number): Observable<Tienda> {
    return this.http.get<Tienda>(`${this.base}/${id}`);
  }

  create(dto: CreateTienda): Observable<Tienda> {
    return this.http.post<Tienda>(this.base, dto);
  }

  update(id: number, dto: Tienda): Observable<Tienda> {
    return this.http.put<Tienda>(`${this.base}/${id}`, {
      sucursal: dto.sucursal,
      direccion: dto.direccion,
      isActive: dto.isActive
    });
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}