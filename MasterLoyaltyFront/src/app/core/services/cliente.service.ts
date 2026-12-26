import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Cliente, CreateCliente, UpdateCliente } from '../models/models';

@Injectable({ providedIn: 'root' })
export class ClienteService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/Cliente`;

  getAll(): Observable<Cliente[]> {
    return this.http.get<Cliente[]>(this.base);
  }

  getById(id: number): Observable<Cliente> {
    return this.http.get<Cliente>(`${this.base}/${id}`);
  }

  create(dto: CreateCliente): Observable<Cliente> {
    return this.http.post<Cliente>(this.base, dto);
  }

  update(id: number, dto: UpdateCliente): Observable<Cliente> {
    return this.http.put<Cliente>(`${this.base}/${id}`, dto);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}