import { Component, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule, FormsModule, RouterLink,
    MatCardModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule
  ],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef); 

  email = '';
  password = '';
  error: string | null = null;
  loading = false;

  login(): void {
    if (!this.email || !this.password) {
      this.error = 'Email y contraseña son obligatorios';
      return;
    }

    this.error = null;
    this.loading = true;

    this.auth.login({ email: this.email, password: this.password }).subscribe({
      next: res => {
        this.loading = false;
        if (res.rol === 'Admin') this.router.navigate(['/tiendas']);
        else this.router.navigate(['/catalogo']);
      },
      error: err => {
        this.loading = false;

        if (err?.status === 401) {
          this.error = 'Credenciales inválidas. Verifica tu email y contraseña.';
        } else if (err?.status === 0) {
          this.error = 'No se pudo conectar con el servidor.';
        } else {
          this.error = err?.error?.message ?? 'Error al iniciar sesión';
        }

        this.cdr.markForCheck(); 
      }
    });
  }
}