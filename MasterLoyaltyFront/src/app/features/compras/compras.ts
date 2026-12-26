import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CarritoService } from '../../core/services/carrito.service';
import { HistorialCompra } from '../../core/models/models';
import { MatTableModule } from '@angular/material/table';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-compras',
  standalone: true,
  imports: [CommonModule, MatTableModule, MatCardModule],
  templateUrl: './compras.html',
  styleUrl: './compras.css'
})
export class Compras implements OnInit {
  private readonly service = inject(CarritoService);
  private readonly cdr = inject(ChangeDetectorRef);

  displayedColumns: string[] = ['descripcion', 'codigo', 'precio', 'cantidad', 'subtotal'];
  historial: HistorialCompra[] = [];
  loading = true;
  error: string | null = null;

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.loading = true;
    this.error = null;
    this.cdr.markForCheck();

    this.service.historial().subscribe({
      next: data => {
        this.historial = data;
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: err => {
        this.error = 'No se pudo cargar el historial: ' + (err?.error?.message ?? err?.message ?? 'error');
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }
}