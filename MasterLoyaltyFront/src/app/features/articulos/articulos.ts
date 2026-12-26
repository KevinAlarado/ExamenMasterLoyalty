import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ArticuloService } from '../../core/services/articulo.service';
import { TiendaService } from '../../core/services/tienda.service';
import { Articulo, Tienda, ArticuloTiendaInput } from '../../core/models/models';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
interface ArticuloForm {
  codigo: string;
  descripcion: string;
  precio: number;
  imagen: string;
  stock: number;
  isActive: boolean;
}

@Component({
  selector: 'app-articulos',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    MatFormFieldModule, MatInputModule, MatButtonModule,
    MatTableModule, MatSelectModule, MatCheckboxModule, MatIconModule, MatCardModule
  ],
  templateUrl: './articulos.html',
  styleUrl: './articulos.css'
})
export class Articulos implements OnInit {
  private readonly service = inject(ArticuloService);
  private readonly tiendaService = inject(TiendaService);
  private readonly cdr = inject(ChangeDetectorRef);

  displayedColumns: string[] = ['articuloId', 'codigo', 'descripcion', 'precio', 'stock', 'isActive', 'acciones'];
  articulos: Articulo[] = [];
  tiendas: Tienda[] = [];
  loading = true;
  error: string | null = null;
  mensaje: string | null = null;

  editandoId: number | null = null;

  // Relación Artículo-Tienda seleccionada
  tiendasSeleccionadas: ArticuloTiendaInput[] = [];

  form: ArticuloForm = this.emptyForm();

  ngOnInit(): void {
    this.cargarTodo();
  }

  private emptyForm(): ArticuloForm {
    return {
      codigo: '',
      descripcion: '',
      precio: 0,
      imagen: '',
      stock: 0,
      isActive: true
    };
  }

  cargarTodo(): void {
    this.loading = true;
    this.error = null;
    this.cdr.markForCheck();

    // Cargar artículos y tiendas en paralelo
    this.service.getAll().subscribe({
      next: arts => {
        this.articulos = arts;
        this.tiendaService.getAll().subscribe({
          next: t => {
            this.tiendas = t;
            this.loading = false;
            this.cdr.markForCheck();
          },
          error: err => {
            this.error = 'No se pudieron cargar las tiendas: ' + (err?.message ?? 'error');
            this.loading = false;
            this.cdr.markForCheck();
          }
        });
      },
      error: err => {
        this.error = 'No se pudieron cargar los artículos: ' + (err?.message ?? 'error');
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  guardar(): void {
    this.error = null;
    this.mensaje = null;

    if (!this.form.codigo?.trim() || !this.form.descripcion?.trim()) {
      this.error = 'Código y descripción son obligatorios';
      return;
    }

    if (this.form.precio < 0 || this.form.stock < 0) {
      this.error = 'Precio y stock no pueden ser negativos';
      return;
    }

    // Filtrar tiendas con stock > 0 (o las seleccionadas explícitamente)
    const tiendasInput = this.tiendasSeleccionadas.filter(t => t.stock > 0);

    if (this.editandoId === null) {
      // Crear
      this.service.create({
        codigo: this.form.codigo.trim(),
        descripcion: this.form.descripcion.trim(),
        precio: this.form.precio,
        imagen: this.form.imagen?.trim() || undefined,
        stock: this.form.stock,
        tiendas: tiendasInput.length > 0 ? tiendasInput : undefined
      }).subscribe({
        next: a => {
          this.mensaje = `Artículo creado: ${a.descripcion}`;
          this.resetForm();
          this.cargarTodo();
        },
        error: err => {
          this.error = err?.error?.message ?? 'Error al crear artículo';
          this.cdr.markForCheck();
        }
      });
    } else {
      // Actualizar
      this.service.update(this.editandoId, {
        codigo: this.form.codigo.trim(),
        descripcion: this.form.descripcion.trim(),
        precio: this.form.precio,
        imagen: this.form.imagen?.trim() || undefined,
        stock: this.form.stock,
        isActive: this.form.isActive,
        tiendas: tiendasInput.length > 0 ? tiendasInput : undefined
      }).subscribe({
        next: a => {
          this.mensaje = `Artículo actualizado: ${a.descripcion}`;
          this.resetForm();
          this.cargarTodo();
        },
        error: err => {
          this.error = err?.error?.message ?? 'Error al actualizar artículo';
          this.cdr.markForCheck();
        }
      });
    }
  }

  editar(a: Articulo): void {
    this.editandoId = a.articuloId;
    this.form = {
      codigo: a.codigo,
      descripcion: a.descripcion,
      precio: a.precio,
      imagen: a.imagen ?? '',
      stock: a.stock,
      isActive: a.isActive
    };

    // Cargar las tiendas que ya tiene este artículo
    this.service.getWithTiendas(a.articuloId).subscribe({
      next: res => {
        this.tiendasSeleccionadas = res.tiendas.map(t => ({
          tiendaId: t.tiendaId,
          stock: t.stock,
          precio: t.precio
        }));
        this.cdr.markForCheck();
      },
      error: () => {
        this.tiendasSeleccionadas = [];
        this.cdr.markForCheck();
      }
    });

    this.cdr.markForCheck();
  }

  eliminar(a: Articulo): void {
    if (!confirm(`¿Eliminar el artículo "${a.descripcion}"?`)) return;
    this.service.delete(a.articuloId).subscribe({
      next: () => this.cargarTodo(),
      error: err => {
        this.error = err?.error?.message ?? 'Error al eliminar artículo';
        this.cdr.markForCheck();
      }
    });
  }

  // --- Gestión de tiendas seleccionadas ---
  agregarTienda(): void {
    this.tiendasSeleccionadas.push({ tiendaId: 0, stock: 1 });
    this.cdr.markForCheck();
  }

  quitarTienda(idx: number): void {
    this.tiendasSeleccionadas.splice(idx, 1);
    this.cdr.markForCheck();
  }

  tiendaYaSeleccionada(tiendaId: number): boolean {
    return this.tiendasSeleccionadas.some(t => t.tiendaId === tiendaId);
  }

  resetForm(): void {
    this.editandoId = null;
    this.form = this.emptyForm();
    this.tiendasSeleccionadas = [];
    this.cdr.markForCheck();
  }
}