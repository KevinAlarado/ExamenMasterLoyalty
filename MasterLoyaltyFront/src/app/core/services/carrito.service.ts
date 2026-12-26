import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, map } from 'rxjs';
import { CarritoItem } from '../models/models';

const CART_KEY = 'ml_cart';

@Injectable({ providedIn: 'root' })
export class CarritoService {
  private readonly _items$ = new BehaviorSubject<CarritoItem[]>(this.load());
  readonly items$ = this._items$.asObservable();
  readonly count$ = this.items$.pipe(map(items => items.reduce((a, i) => a + i.cantidad, 0)));
  readonly total$ = this.items$.pipe(map(items => items.reduce((a, i) => a + i.subtotal, 0)));

  add(item: Omit<CarritoItem, 'subtotal'>): void {
    const items = [...this._items$.value];
    const idx = items.findIndex(i => i.articuloId === item.articuloId);
    if (idx >= 0) {
      items[idx] = { ...items[idx], cantidad: items[idx].cantidad + item.cantidad };
      items[idx].subtotal = items[idx].precioUnitario * items[idx].cantidad;
    } else {
      items.push({ ...item, subtotal: item.precioUnitario * item.cantidad });
    }
    this.commit(items);
  }

  updateCantidad(articuloId: number, cantidad: number): void {
    const items = this._items$.value.map(i =>
      i.articuloId === articuloId
        ? { ...i, cantidad, subtotal: i.precioUnitario * cantidad }
        : i
    ).filter(i => i.cantidad > 0);
    this.commit(items);
  }

  remove(articuloId: number): void {
    this.commit(this._items$.value.filter(i => i.articuloId !== articuloId));
  }

  clear(): void {
    this.commit([]);
  }

  private commit(items: CarritoItem[]): void {
    this._items$.next(items);
    localStorage.setItem(CART_KEY, JSON.stringify(items));
  }

  private load(): CarritoItem[] {
    const raw = localStorage.getItem(CART_KEY);
    return raw ? JSON.parse(raw) : [];
  }
}