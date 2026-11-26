import { Component, computed, inject } from '@angular/core';
import { Router } from '@angular/router';
import { SesionService } from '../../../core/services/sesion.service';

const MESES = [
  'enero', 'febrero', 'marzo', 'abril', 'mayo', 'junio',
  'julio', 'agosto', 'septiembre', 'octubre', 'noviembre', 'diciembre'
];

interface OpcionMenu {
  id: string;
  etiqueta: string;
  icono: 'grupos' | 'busqueda' | 'docentes' | 'ciclo';
  // Ruta a la que lleva el botón. Se completa cuando se programe cada función.
  ruta?: string;
}

@Component({
  selector: 'app-menu-director',
  imports: [],
  templateUrl: './menu-director.html',
  styleUrl: './menu-director.css'
})
export class MenuDirector {
  private readonly sesion = inject(SesionService);
  private readonly router = inject(Router);

  protected readonly nombreDirector = computed(() => this.sesion.usuario()?.nombre ?? '');
  protected readonly fechaHoy = this.formatearFecha(new Date());

  protected readonly opciones: OpcionMenu[] = [
    { id: 'grupos', etiqueta: 'Información de grupos', icono: 'grupos', ruta: '/director/informacion-grupos' },
    { id: 'alumnos', etiqueta: 'Búsqueda de alumnos', icono: 'busqueda', ruta: '/director/busqueda-alumnos' },
    { id: 'docentes', etiqueta: 'Gestión de docentes', icono: 'docentes', ruta: '/director/docentes' },
    { id: 'ciclo', etiqueta: 'Configuración del ciclo escolar', icono: 'ciclo', ruta: '/director/ciclos' }
  ];

  protected abrir(opcion: OpcionMenu): void {
    if (opcion.ruta) {
      this.router.navigateByUrl(opcion.ruta);
    }
  }

  protected cerrarSesion(): void {
    this.sesion.cerrar();
    this.router.navigateByUrl('/login');
  }

  private formatearFecha(fecha: Date): string {
    return `${fecha.getDate()}-${MESES[fecha.getMonth()]}-${fecha.getFullYear()}`;
  }
}
