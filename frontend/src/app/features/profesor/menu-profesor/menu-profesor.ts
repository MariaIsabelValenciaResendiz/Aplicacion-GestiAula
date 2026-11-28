import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { SesionService } from '../../../core/services/sesion.service';

/** Una opción del menú: texto visible, nombre del icono (public/img) y ruta destino. */
interface OpcionMenu {
  texto: string;
  icono: string;
  ruta: string;
}

/**
 * ViewModel del menú principal del Profesor.
 *
 * Muestra las 6 pantallas del módulo en una sola página (3 x 2) y, debajo,
 * el botón "Cerrar sesión". Registrar alumno ya incluye al tutor y Calificaciones
 * ya incluye "Buscar alumno", por eso bastan 6 tarjetas.
 * "Cerrar sesión" por ahora solo regresa a /login (cuando exista el login real
 * aquí se borrará la sesión).
 */
@Component({
  selector: 'app-menu-profesor',
  imports: [RouterLink],
  templateUrl: './menu-profesor.html',
  styleUrl: './menu-profesor.css'
})
export class MenuProfesor {
  private readonly router = inject(Router);
  private readonly sesion = inject(SesionService);

  /** Pantallas del módulo, en el orden en que se dibujan (de izquierda a derecha, de arriba abajo). */
  protected readonly opciones: OpcionMenu[] = [
    { texto: 'Registrar alumno', icono: 'registrar-alumno', ruta: '/profesor/registrar-alumno' },
    { texto: 'Registrar Asignaturas', icono: 'asignaturas', ruta: '/profesor/asignaturas' },
    { texto: 'Registro de actividades', icono: 'actividades', ruta: '/profesor/actividades' },
    { texto: 'Registro de exámenes', icono: 'examenes', ruta: '/profesor/examenes' },
    { texto: 'Calificaciones', icono: 'calificaciones', ruta: '/profesor/calificaciones' },
    { texto: 'Lista grupal', icono: 'lista-grupal', ruta: '/profesor/lista-grupal' }
  ];

  

    /** Cierra la sesión (borra al usuario guardado) y vuelve a la pantalla de login. */
  protected cerrarSesion(): void {
    this.sesion.cerrar();
    this.router.navigate(['/login']);
  }
}