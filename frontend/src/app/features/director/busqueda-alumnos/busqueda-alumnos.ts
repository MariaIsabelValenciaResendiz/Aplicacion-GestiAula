import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { catchError, debounceTime, distinctUntilChanged, of, startWith, switchMap, tap } from 'rxjs';

import { AlumnoDetalle } from './models/alumno-detalle.model';
import { AlumnoResumen } from './models/alumno-resumen.model';
import { BusquedaAlumnosService } from './services/busqueda-alumnos.service';

/**
 * ViewModel (MVVM) de la pantalla Búsqueda de alumnos del Director.
 * Izquierda: buscador y lista de resultados. Derecha: información del alumno elegido.
 */
@Component({
  selector: 'app-busqueda-alumnos',
  imports: [ReactiveFormsModule],
  templateUrl: './busqueda-alumnos.html',
  styleUrl: './busqueda-alumnos.css',
})
export class BusquedaAlumnos {
  private readonly servicio = inject(BusquedaAlumnosService);
  private readonly router = inject(Router);

  /** Texto del buscador. */
  protected readonly busqueda = new FormControl('', { nonNullable: true });

  // Estado de la pantalla. Son signals: al cambiar, Angular redibuja la vista.
  protected readonly resultados = signal<AlumnoResumen[]>([]);
  protected readonly detalle = signal<AlumnoDetalle | null>(null);
  protected readonly seleccionadoId = signal<number | null>(null);

  protected readonly buscando = signal(false);
  protected readonly cargandoDetalle = signal(false);

  /** Mensaje de error (rojo). */
  protected readonly aviso = signal<string | null>(null);

  constructor() {
    // Busca 300 ms después de dejar de escribir; si llega otra búsqueda, descarta la anterior.
    this.busqueda.valueChanges
      .pipe(
        debounceTime(300),
        startWith(''), // al abrir la pantalla se muestran los primeros alumnos
        distinctUntilChanged(),
        tap(() => {
          this.buscando.set(true);
          this.aviso.set(null);
        }),
        switchMap((texto) =>
          this.servicio.buscar(texto.trim()).pipe(
            catchError((e: HttpErrorResponse) => {
              this.aviso.set(this.textoError(e));
              return of(null);
            }),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((lista) => {
        this.buscando.set(false);
        if (lista) this.resultados.set(lista);
      });
  }

  /** Pide la información del alumno elegido. */
  protected seleccionar(alumno: AlumnoResumen): void {
    this.seleccionadoId.set(alumno.idAlumno);
    this.detalle.set(null);
    this.aviso.set(null);
    this.cargandoDetalle.set(true);

    this.servicio.detalle(alumno.idAlumno).subscribe({
      next: (d) => {
        if (this.seleccionadoId() !== alumno.idAlumno) return; // ya se eligió otro alumno
        this.cargandoDetalle.set(false);
        this.detalle.set(d);
      },
      error: (e: HttpErrorResponse) => {
        if (this.seleccionadoId() !== alumno.idAlumno) return;
        this.cargandoDetalle.set(false);
        this.aviso.set(this.textoError(e));
      },
    });
  }

  /** "2026-08-24T00:00:00" → "24/08/2026" (solo la parte de la fecha). */
  protected fecha(valor: string): string {
    const [anio, mes, dia] = valor.slice(0, 10).split('-');
    return `${dia}/${mes}/${anio}`;
  }

  protected regresar(): void {
    this.router.navigate(['/director']);
  }

  /** La API responde {title, status, detail}: al usuario se le muestra "detail". */
  private textoError(e: HttpErrorResponse): string {
    if (e.status === 0) return 'No hay conexión con el servidor. Verifica que la API esté corriendo.';
    return e.error?.detail ?? e.error?.title ?? 'No se pudo completar la operación.';
  }
}
