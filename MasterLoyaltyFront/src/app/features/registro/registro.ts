import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-registro',
  standalone: true,
  imports: [
    CommonModule, FormsModule, RouterLink,
    MatCardModule, MatFormFieldModule, MatInputModule, MatButtonModule
  ],
  templateUrl: './registro.html',
  styleUrl: './registro.css'
})
export class Registro {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  nombre = '';
  apellidos = '';
  direccion = '';
  email = '';
  password = '';
  confirmPassword = '';
  error: string | null = null;
  loading = false;

  register(): void {
    this.error = null;

    if (!this.nombre.trim() || !this.apellidos.trim()) {
      this.error = 'Nombre y apellidos son obligatorios';
      return;
    }

    if (!this.email.trim() || !this.password) {
      this.error = 'Email y contraseña son obligatorios';
      return;
    }

    if (this.password.length < 6) {
      this.error = 'La contraseña debe tener al menos 6 caracteres';
      return;
    }

    if (this.password !== this.confirmPassword) {
      this.error = 'Las contraseñas no coinciden';
      return;
    }

    this.loading = true;

    this.auth.register({
      nombre: this.nombre.trim(),
      apellidos: this.apellidos.trim(),
      direccion: this.direccion?.trim() || undefined,
      email: this.email.trim(),
      password: this.password
    }).subscribe({
      next: () => {
        this.loading = false;
        this.router.navigate(['/catalogo']);
      },
      error: err => {
        this.loading = false;
        this.error = err?.error?.message ?? 'No se pudo completar el registro';
      }
    });
  }
}