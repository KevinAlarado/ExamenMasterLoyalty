import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CarritoService } from '../../core/services/carrito.service';
import { Carrito, CompraResult, HistorialCompra } from '../../core/models/models';

@Component({
  selector: 'app-carrito',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './carrito.html',
  styleUrl: './carrito.css'
})
export class CarritoComponent implements OnInit {
  private readonly service = inject(CarritoService);
  private readonly cdr = inject(ChangeDetectorRef);

  carrito: Carrito | null = null;
  loading = true;
  error: string | null = null;
  compra: CompraResult | null = null;
  historial: HistorialCompra[] = [];

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.loading = true;
    this.error = null;
    this.cdr.markForCheck();
    this.service.load().subscribe({
      next: c => { this.carrito = c; this.loading = false; this.cdr.markForCheck(); },
      error: err => {
        this.error = 'No se pudo cargar el carrito: ' + (err?.message ?? 'error');
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  cambiarCantidad(articuloId: number, cantidad: number): void {
    if (cantidad <= 0) { this.quitar(articuloId); return; }
    this.service.update(articuloId, cantidad).subscribe({
      next: c => { this.carrito = c; this.cdr.markForCheck(); },
      error: err => {
        this.error = err?.error?.message ?? 'No se pudo actualizar';
        this.cdr.markForCheck();
      }
    });
  }

  quitar(articuloId: number): void {
    this.service.remove(articuloId).subscribe({
      next: c => { this.carrito = c; this.cdr.markForCheck(); },
      error: err => { this.error = err?.error?.message ?? 'No se pudo quitar'; this.cdr.markForCheck(); }
    });
  }

  vaciar(): void {
    if (!confirm('¿Vaciar el carrito?')) return;
    this.service.clear().subscribe({
      next: c => { this.carrito = c; this.cdr.markForCheck(); },
      error: err => { this.error = err?.error?.message ?? 'No se pudo vaciar'; this.cdr.markForCheck(); }
    });
  }

  comprar(): void {
    if (!this.carrito || this.carrito.items.length === 0) return;
    if (!confirm(`¿Confirmar compra por $${this.carrito.total.toFixed(2)}?`)) return;

    const clienteId = this.carrito.clienteId;

    this.service.checkout().subscribe
    ({
      next: res => {
        this.compra = res;
        this.carrito = { clienteId, items: [], total: 0, totalUnidades: 0 };
        this.cargar();   
        this.cdr.markForCheck();
      },
      error: err => {
        this.error = err?.error?.message ?? 'No se pudo completar la compra';
        this.cdr.markForCheck();
      }
    });
  }

}