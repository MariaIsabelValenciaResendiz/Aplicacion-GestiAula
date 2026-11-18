import { Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

/** Una opción del menú: texto visible, nombre del icono (public/img) y ruta destino. */
interface OpcionMenu {
  texto: string;
  icono: string;
  ruta: string;
}

/**
 * ViewModel del menú principal del Profesor.
 *
 * Muestra 7 opciones repartidas en dos páginas con flechas (como en el diseño).
 * "Cerrar sesión" no es una ruta normal: por ahora solo regresa a /login
 * (cuando exista el login real aquí se borrará la sesión).
 */
@Component({
  selector: 'app-menu-profesor',
  imports: [RouterLink],
  templateUrl: './menu-profesor.html',
  styleUrl: './menu-profesor.css'
})
export class MenuProfesor {
  private readonly router = inject(Router);

  /** Ruta especial que no navega al /profesor sino que cierra la sesión. */
  private static readonly SALIR = 'salir';

  /** Opciones agrupadas por página del menú. */
  protected readonly paginas: OpcionMenu[][] = [
    [
      { texto: 'Registrar alumno', icono: 'registrar-alumno', ruta: '/profesor/registrar-alumno' },
      { texto: 'Registrar Asignaturas', icono: 'asignaturas', ruta: '/profesor/asignaturas' },
      { texto: 'Registro de actividades', icono: 'actividades', ruta: '/profesor/actividades' },
      { texto: 'Registro de exámenes', icono: 'examenes', ruta: '/profesor/examenes' }
    ],
    [
      { texto: 'Calificaciones', icono: 'calificaciones', ruta: '/profesor/calificaciones' },
      { texto: 'Lista grupal', icono: 'lista-grupal', ruta: '/profesor/lista-grupal' },
      { texto: 'Cerrar sesión', icono: 'cerrar-sesion', ruta: MenuProfesor.SALIR }
    ]
  ];

  /** Página visible: 0 = primera, 1 = segunda. */
  protected readonly pagina = signal(0);

  /** Opciones de la página actual. */
  protected readonly opcionesVisibles = computed(() => this.paginas[this.pagina()]);

  /** Indica si una opción es la de cerrar sesión (no usa routerLink). */
  protected esSalir(o: OpcionMenu): boolean {
    return o.ruta === MenuProfesor.SALIR;
  }

  /** Cierra la sesión: por ahora solo vuelve a la pantalla de login. */
  protected cerrarSesion(): void {
    this.router.navigate(['/login']);
  }

  protected siguiente(): void {
    this.pagina.set(1);
  }

  protected anterior(): void {
    this.pagina.set(0);
  }
}
