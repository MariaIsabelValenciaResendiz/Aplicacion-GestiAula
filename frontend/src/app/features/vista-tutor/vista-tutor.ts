import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { AlumnoDelTutor } from './models/alumno-del-tutor.model';
import { VistaTutorService } from './services/vista-tutor.service';

/**
 * ViewModel de la pantalla del Tutor: guarda el estado de la pantalla y
 * decide qué hacer cuando el usuario abre la pantalla o pulsa "Reintentar".
 * Solo consulta: el tutor no edita nada.
 */
@Component({
  selector: 'app-vista-tutor',
  templateUrl: './vista-tutor.html',
  styleUrl: './vista-tutor.css'
})
export class VistaTutor implements OnInit {
  private readonly servicio = inject(VistaTutorService);

  protected readonly alumno = signal<AlumnoDelTutor | null>(null);
  protected readonly cargando = signal(true);
  protected readonly mensajeError = signal('');

  // Nombre completo del alumno, por ejemplo "Mateo Ramirez Perez".
  protected readonly nombreCompleto = computed(() => {
    const a = this.alumno();
    return a ? `${a.nombre} ${a.apellido1} ${a.apellido2}`.trim() : '';
  });

  // Grado y grupo juntos, por ejemplo "5° A".
  protected readonly grupoCompleto = computed(() => {
    const a = this.alumno();
    return a ? `${a.grado}° ${a.grupo}` : '';
  });

  ngOnInit(): void {
    this.cargarAlumno();
  }

  protected cargarAlumno(): void {
    this.cargando.set(true);
    this.mensajeError.set('');

    this.servicio.consultarAlumno().subscribe({
      next: (datos) => {
        this.alumno.set(datos);
        this.cargando.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.cargando.set(false);
        this.mensajeError.set(this.textoDeError(error.status));
      }
    });
  }

  private textoDeError(estado: number): string {
    switch (estado) {
      case 401:
        return 'Tu sesión no es válida. Inicia sesión de nuevo.';
      case 403:
        return 'No tienes permiso para ver esta información.';
      case 404:
        return 'No se encontró al alumno.';
      default:
        return 'No se pudo conectar con el servidor. Inténtalo de nuevo.';
    }
  }
}
