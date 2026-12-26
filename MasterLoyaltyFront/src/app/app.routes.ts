import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';



export const routes: Routes = [
  { path: '', redirectTo: 'catalogo', pathMatch: 'full' },
  { path: 'login',    loadComponent: () => import('./features/login/login').then(m => m.Login) },
  { path: 'catalogo', loadComponent: () => import('./features/catalogo/catalogo').then(m => m.Catalogo) },
  { path: 'carrito',  canActivate: [authGuard], loadComponent: () => import('./features/carrito/carrito').then(m => m.Carrito) },
  { path: 'tiendas',  loadComponent: () => import('./features/tiendas/tiendas').then(m => m.Tiendas) },
  { path: '**', redirectTo: 'catalogo' }
];