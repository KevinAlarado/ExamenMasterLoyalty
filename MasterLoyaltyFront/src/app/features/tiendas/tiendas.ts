import { Component, OnInit, inject, ChangeDetectorRef  } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TiendaService } from '../../core/services/tienda.service';
import { Tienda, CreateTienda } from '../../core/models/models';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-tiendas',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    MatFormFieldModule, MatInputModule, MatButtonModule,
    MatTableModule, MatCheckboxModule, MatCardModule, MatIconModule
  ],
  templateUrl: './tiendas.html',
  styleUrl: './tiendas.css'
})
export class Tiendas implements OnInit {
  private readonly service = inject(TiendaService);
  private readonly cdr = inject(ChangeDetectorRef);

  displayedColumns: string[] = ['tiendaId', 'sucursal', 'direccion', 'isActive', 'acciones']
  tiendas: Tienda[] = [];
  loading = false;
  error: string | null = null;

  // Formulario
  editandoId: number | null = null;
  form: CreateTienda & { isActive?: boolean } = { sucursal: '', direccion: '' };

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.loading = true;
    this.error = null;
    this.cdr.markForCheck();
    this.service.getAll().subscribe({
      next: data => { 
        this.tiendas = data; 
        this.loading = false; 
        this.cdr.markForCheck();
      },
      error: err => {
        this.error = 'No se pudieron cargar las tiendas: ' + (err?.message ?? 'error desconocido');
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  guardar(): void {
    if (!this.form.sucursal?.trim()) {
      this.error = 'La sucursal es obligatoria';
      return;
    }

    if (this.editandoId === null) {
      this.service.create({
        sucursal: this.form.sucursal.trim(),
        direccion: this.form.direccion?.trim() || undefined
      }).subscribe({
        next: () => { this.resetForm(); this.cargar(); },
        error: err => this.error = err?.error?.message ?? 'Error al crear'
      });
    } else {
      const actual = this.tiendas.find(t => t.tiendaId === this.editandoId);
      this.service.update(this.editandoId, {
        tiendaId: this.editandoId,
        sucursal: this.form.sucursal.trim(),
        direccion: this.form.direccion?.trim() || undefined,
        isActive: this.form.isActive ?? actual?.isActive ?? true
      }).subscribe({
        next: () => { this.resetForm(); this.cargar(); },
        error: err => this.error = err?.error?.message ?? 'Error al actualizar'
      });
    }
  }

  editar(t: Tienda): void {
    this.editandoId = t.tiendaId;
    this.form = { sucursal: t.sucursal, direccion: t.direccion, isActive: t.isActive };
  }

  eliminar(t: Tienda): void {
    if (!confirm(`¿Eliminar la tienda "${t.sucursal}"?`)) return;
    this.service.delete(t.tiendaId).subscribe({
      next: () => this.cargar(),
      error: err => this.error = err?.error?.message ?? 'Error al eliminar'
    });
  }

  resetForm(): void {
    this.editandoId = null;
    this.form = { sucursal: '', direccion: '' };
  }
}