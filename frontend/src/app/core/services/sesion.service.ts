import { Injectable, computed, signal } from '@angular/core';
import { UsuarioSesion } from '../models/usuario-sesion.model';

const CLAVE_SESION = 'gestiaula.sesion';

@Injectable({ providedIn: 'root' })
export class SesionService {
  private readonly usuarioActual = signal<UsuarioSesion | null>(this.leerGuardada());

  readonly usuario = this.usuarioActual.asReadonly();
  readonly haIniciadoSesion = computed(() => this.usuarioActual() !== null);

    readonly token = computed(() => this.usuarioActual()?.token ?? null);

  iniciar(usuario: UsuarioSesion): void {
    this.usuarioActual.set(usuario);
    try {
      sessionStorage.setItem(CLAVE_SESION, JSON.stringify(usuario));
    } catch {
      // Si el navegador no permite guardar, la sesión queda solo en memoria.
    }
  }

  cerrar(): void {
    this.usuarioActual.set(null);
    try {
      sessionStorage.removeItem(CLAVE_SESION);
    } catch {
      // Sin acceso al almacenamiento no hay nada que borrar.
    }
  }

  private leerGuardada(): UsuarioSesion | null {
    try {
      const texto = sessionStorage.getItem(CLAVE_SESION);
      return texto ? (JSON.parse(texto) as UsuarioSesion) : null;
    } catch {
      return null;
    }
  }
}