import { Component, OnInit, inject, ChangeDetectorRef  } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ArticuloService } from '../../core/services/articulo.service';
import { CarritoService } from '../../core/services/carrito.service';
import { AuthService } from '../../core/services/auth.service';
import { Router } from '@angular/router';
import { Articulo } from '../../core/models/models';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

import { LayoutService } from '../../core/services/estilo/layout.service';

@Component({
  selector: 'app-catalogo',
  standalone: true,
  imports: 
  [
    CommonModule,
    MatCardModule,    
    MatButtonModule,
    MatIconModule
  ],
  templateUrl: './catalogo.html',
  styleUrl: './catalogo.css'
})
export class Catalogo implements OnInit {
  private readonly service = inject(ArticuloService);
  private readonly carrito = inject(CarritoService);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly layout = inject(LayoutService);
  
  isMobile$ = this.layout.isMobile$;

  articulos: Articulo[] = [];
  loading = true;        
  error: string | null = null;
  mensaje: string | null = null;

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {

    this.loading = true;
    this.error = null;
    this.cdr.markForCheck(); 

    this.service.getAll().subscribe({

      next: data => {
        this.articulos = data;
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: err => {
        this.error = 'No se pudieron cargar los artículos: ' + (err?.message ?? 'error');
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  agregar(a: Articulo): void {
    if (!this.auth.isLoggedIn) {
      this.router.navigate(['/login']);
      return;
    }
    this.mensaje = null;
    this.carrito.add(a.articuloId, 1).subscribe({
      next: c => {
        this.mensaje = `Agregado: ${a.descripcion} (${c.totalUnidades} en carrito)`;
        this.cdr.markForCheck();
      },
      error: err => {
        this.mensaje = err?.error?.message ?? 'No se pudo agregar al carrito';
        this.cdr.markForCheck();
      }
    });
  }
}