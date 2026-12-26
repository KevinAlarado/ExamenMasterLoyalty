import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ClienteService } from '../../core/services/cliente.service';
import { Cliente } from '../../core/models/models';

import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';

interface ClienteForm {
  nombre: string;
  apellidos: string;
  direccion: string;
  email: string;
  password: string;
  rol: string;
  isActive: boolean;
}

@Component({
  selector: 'app-clientes',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    MatFormFieldModule, MatInputModule, MatButtonModule,
    MatTableModule, MatSelectModule, MatCheckboxModule, MatIconModule, MatCardModule
  ],
  templateUrl: './clientes.html',
  styleUrl: './clientes.css'
})
export class Clientes implements OnInit {
  private readonly service = inject(ClienteService);
  private readonly cdr = inject(ChangeDetectorRef);

  displayedColumns: string[] = [
    'clienteId', 'nombre', 'apellidos', 'direccion',
    'email', 'rol', 'isActive', 'acciones'
  ];
  
  clientes: Cliente[] = [];
  loading = true;
  error: string | null = null;
  mensaje: string | null = null;

  editandoId: number | null = null;

  form: ClienteForm = this.emptyForm();

  ngOnInit(): void {
    this.cargar();
  }

  private emptyForm(): ClienteForm {
    return {
      nombre: '',
      apellidos: '',
      direccion: '',
      email: '',
      password: '',
      rol: 'Cliente',
      isActive: true
    };
  }

  cargar(): void {
    this.loading = true;
    this.error = null;
    this.cdr.markForCheck();
    this.service.getAll().subscribe({
      next: data => {
        this.clientes = data;
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: err => {
        this.error = err?.status === 403
          ? 'Solo administradores pueden ver clientes'
          : (err?.error?.message ?? 'No se pudieron cargar los clientes');
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  guardar(): void {
    this.error = null;
    this.mensaje = null;

    if (!this.form.nombre?.trim() || !this.form.apellidos?.trim()) {
      this.error = 'Nombre y apellidos son obligatorios';
      return;
    }

    if (this.editandoId === null) {
      // Crear
      if (!this.form.email?.trim() || !this.form.password) {
        this.error = 'Email y contraseña son obligatorios';
        return;
      }

      this.service.create({
        nombre: this.form.nombre.trim(),
        apellidos: this.form.apellidos.trim(),
        direccion: this.form.direccion?.trim() || undefined,
        email: this.form.email.trim(),
        password: this.form.password,
        rol: this.form.rol
      }).subscribe({
        next: c => {
          this.mensaje = `Cliente creado: ${c.nombre} ${c.apellidos}`;
          this.resetForm();
          this.cargar();
        },
        error: err => {
          this.error = err?.error?.message ?? 'Error al crear cliente';
          this.cdr.markForCheck();
        }
      });
    } else {
      // Actualizar (sin email ni password)
      this.service.update(this.editandoId, {
        nombre: this.form.nombre.trim(),
        apellidos: this.form.apellidos.trim(),
        direccion: this.form.direccion?.trim() || undefined,
        isActive: this.form.isActive
      }).subscribe({
        next: c => {
          this.mensaje = `Cliente actualizado: ${c.nombre} ${c.apellidos}`;
          this.resetForm();
          this.cargar();
        },
        error: err => {
          this.error = err?.error?.message ?? 'Error al actualizar cliente';
          this.cdr.markForCheck();
        }
      });
    }
  }

  editar(c: Cliente): void {
    this.editandoId = c.clienteId;
    this.form = {
      nombre: c.nombre,
      apellidos: c.apellidos,
      direccion: c.direccion ?? '',
      email: c.email,       // solo informativo, no se envía en update
      password: '',          // vacío, no se edita
      rol: c.rol,
      isActive: c.isActive
    };
    this.cdr.markForCheck();
  }

  eliminar(c: Cliente): void {
    if (!confirm(`¿Eliminar al cliente "${c.nombre} ${c.apellidos}"?`)) return;
    this.service.delete(c.clienteId).subscribe({
      next: () => this.cargar(),
      error: err => {
        this.error = err?.error?.message ?? 'Error al eliminar cliente';
        this.cdr.markForCheck();
      }
    });
  }

  resetForm(): void {
    this.editandoId = null;
    this.form = this.emptyForm();
    this.cdr.markForCheck();
  }
}