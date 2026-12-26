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

export interface ArticuloTiendaInput {
  tiendaId: number;
  stock: number;
  precio?: number;
}

export interface CreateArticulo {
  codigo: string;
  descripcion: string;
  precio: number;
  imagen?: string;
  stock: number;
  tiendas?: ArticuloTiendaInput[];
}

export interface UpdateArticulo {
  codigo: string;
  descripcion: string;
  precio: number;
  imagen?: string;
  stock: number;
  isActive: boolean;
  tiendas?: ArticuloTiendaInput[];
}

export interface ArticuloTiendaDto {
  tiendaId: number;
  sucursal: string;
  direccion?: string;
  stock: number;
  precio?: number;
  fecha: string;
}

export interface ArticuloConTiendas {
  articulo: Articulo;
  tiendas: ArticuloTiendaDto[];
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

export interface CreateCliente {
  nombre: string;
  apellidos: string;
  direccion?: string;
  email: string;
  password: string;
  rol?: string;
}

export interface UpdateCliente {
  nombre: string;
  apellidos: string;
  direccion?: string;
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


export interface RegisterRequest {
  nombre: string;
  apellidos: string;
  direccion?: string;
  email: string;
  password: string;
}

export interface CarritoItem {
  articuloId: number;
  codigo: string;
  descripcion: string;
  imagen?: string;
  precioUnitario: number;
  cantidad: number;
  subtotal: number;
  fecha: string;
}

export interface Carrito {
  clienteId: number;
  items: CarritoItem[];
  total: number;
  totalUnidades: number;
}

export interface CompraResult {
  clienteId: number;
  fechaCompra: string;
  items: CarritoItem[];
  total: number;
  totalUnidades: number;
}

export interface HistorialCompra {
  fechaCompra: string;
  items: CarritoItem[];
  total: number;
  totalUnidades: number;
}