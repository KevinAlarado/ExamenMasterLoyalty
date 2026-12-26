import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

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
        if (res.rol === 'Admin') {
          this.router.navigate(['/tiendas']);
        } else {
          this.router.navigate(['/catalogo']);
        }
      },
      error: err => {
        this.loading = false;
        this.error = err?.status === 401
          ? 'Credenciales inválidas'
          : 'Error al iniciar sesión';
      }
    });
  }
}