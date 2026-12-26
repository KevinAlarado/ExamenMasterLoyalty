import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  { 
    path: '', 
    redirectTo: 'catalogo', 
    pathMatch: 'full' 
  },
  { 
    path: 'login',    
    loadComponent: () => import('./features/login/login').then(m => m.Login) 
  },
  { 
    path: 'catalogo', 
    loadComponent: () => import('./features/catalogo/catalogo').then(m => m.Catalogo) },
  {
    path: 'carrito',
    canActivate: [authGuard],
    loadComponent: () => import('./features/carrito/carrito').then(m => m.CarritoComponent)
  },
  {
    path: 'tiendas',
    canActivate: [authGuard, roleGuard(['Admin'])],
    loadComponent: () => import('./features/tiendas/tiendas').then(m => m.Tiendas)
  },
  {
    path: 'clientes',
    canActivate: [authGuard, roleGuard(['Admin'])],
    loadComponent: () => import('./features/clientes/clientes').then(m => m.Clientes)
  },
  {
    path: 'articulos',
    canActivate: [authGuard, roleGuard(['Admin'])],
    loadComponent: () => import('./features/articulos/articulos').then(m => m.Articulos)
  },
  {
    path: 'compras',
    canActivate: [authGuard],
    loadComponent: () => import('./features/compras/compras').then(m => m.Compras)
  },
  { 
    path: 'registro', 
    loadComponent: () => import('./features/registro/registro').then(m => m.Registro) 
  },
  { path: '**', redirectTo: 'catalogo' }
];