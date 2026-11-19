import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';

import { formatearFecha } from '../../../shared/utils/formatear-fecha';

/**
 * ViewModel del marco común del Profesor (encabezado + zona de contenido + franja inferior).
 *
 * Responsabilidad única: mostrar el logo y la fecha de hoy y dejar un
 * <router-outlet> donde Angular dibuja cada pantalla hija (menú, registrar alumno, etc.).
 *
 * El usuario conectado (ej. "Prof. Valeria") se agregará cuando exista el login;
 * por ahora el espacio queda reservado en el HTML.
 */
@Component({
  selector: 'app-profesor-layout',
  imports: [RouterOutlet, RouterLink],
  templateUrl: './profesor-layout.html',
  styleUrl: './profesor-layout.css'
})
export class ProfesorLayout {
  /** Fecha de hoy leída del reloj del navegador, ya con formato "17-noviembre-2026". */
  protected readonly fechaHoy = formatearFecha();
}
