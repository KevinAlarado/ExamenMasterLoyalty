export interface Tienda {
  tiendaId: number;
  sucursal: string;
  direccion?: string;
  isActive: boolean;
}

export interface CreateTienda {
  sucursal: string;
  direccion?: string;
}

export interface Articulo {
  articuloId: number;
  codigo: string;
  descripcion: string;
  precio: number;
  imagen?: string;
  stock: number;
  isActive: boolean;
}

export interface Cliente {
  clienteId: number;
  nombre: string;
  apellidos: string;
  direccion?: string;
  email: string;
  rol: string;
  isActive: boolean;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  email: string;
  nombre: string;
  rol: string;
  clienteId: number;
  expiresAt: string;
}

export interface CarritoItem {
  articuloId: number;
  codigo: string;
  descripcion: string;
  imagen?: string;
  precioUnitario: number;
  cantidad: number;
  subtotal: number;
}