import { Injectable, inject, DOCUMENT } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly document = inject(DOCUMENT);
  private readonly STORAGE_KEY = 'ml_theme';

  constructor() {
    this.cargarTemaGuardado();
  }

  toggleDarkMode(): void {
    const body = this.document.body;
    body.classList.toggle('dark-mode');
    const esOscuro = body.classList.contains('dark-mode');
    localStorage.setItem(this.STORAGE_KEY, esOscuro ? 'dark' : 'light');
  }

  esOscuro(): boolean {
    return this.document.body.classList.contains('dark-mode');
  }

  private cargarTemaGuardado(): void {
    const guardado = localStorage.getItem(this.STORAGE_KEY);
    if (guardado === 'dark') {
      this.document.body.classList.add('dark-mode');
    }
  }
}