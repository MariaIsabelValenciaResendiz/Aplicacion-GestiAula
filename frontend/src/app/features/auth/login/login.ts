import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { SesionService } from '../../../core/services/sesion.service';
import { rutaInicioPorRol } from '../../../core/utils/ruta-inicio-por-rol';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  private readonly authService = inject(AuthService);
  private readonly sesion = inject(SesionService);
  private readonly router = inject(Router);

  protected usuario = '';
  protected contrasena = '';
  protected readonly mostrarContrasena = signal(false);
  protected readonly cargando = signal(false);
  protected readonly mensajeError = signal('');

  protected alternarContrasena(): void {
    this.mostrarContrasena.update(valor => !valor);
  }

  protected iniciarSesion(): void {
    this.mensajeError.set('');

    if (!this.usuario.trim() || !this.contrasena) {
      this.mensajeError.set('Escribe tu usuario y tu contraseña.');
      return;
    }

    this.cargando.set(true);
    this.authService
      .iniciarSesion({ usuario: this.usuario.trim(), contrasena: this.contrasena })
      .subscribe({
        next: (respuesta) => {
          this.cargando.set(false);
          this.sesion.iniciar(respuesta);
          this.router.navigateByUrl(rutaInicioPorRol(respuesta.rol));
        },
        error: (error: HttpErrorResponse) => {
          this.cargando.set(false);
          this.mensajeError.set(
            error.status === 401
              ? 'Usuario o contraseña incorrectos.'
              : 'No se pudo conectar con el servidor. Inténtalo de nuevo.'
          );
        }
      });
  }
}