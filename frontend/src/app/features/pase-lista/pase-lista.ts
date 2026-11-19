import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';

import { AlumnoLista } from '../../shared/models/alumno-lista.model';
import { GrupoOpcion } from '../../shared/models/grupo-opcion.model';
import { ConsultasGrupoService } from '../../shared/services/consultas-grupo.service';
import { fechaIso } from '../../shared/utils/fecha-iso';
import { EstadoAsistencia } from './models/estado-asistencia.model';
import { NuevaAsistencia } from './models/nueva-asistencia.model';
import { AsistenciaService } from './services/asistencia.service';

/**
 * ViewModel de la pantalla "Pase de lista" (MVVM).
 * - View: pase-lista.html.   - ViewModel: esta clase (estado en signals y acciones).
 * - Model: las interfaces de /models y los servicios.
 */
@Component({
  selector: 'app-pase-lista',
  imports: [ReactiveFormsModule],
  templateUrl: './pase-lista.html',
  styleUrl: './pase-lista.css'
})
export class PaseLista {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly consultas = inject(ConsultasGrupoService);
  private readonly api = inject(AsistenciaService);
  private readonly router = inject(Router);

  protected readonly grupos = signal<GrupoOpcion[]>([]);
  protected readonly alumnos = signal<AlumnoLista[]>([]);

  /** Estado de cada alumno, en el mismo orden que alumnos(). Todos inician "Presente". */
  protected readonly estados = signal<EstadoAsistencia[]>([]);

  protected readonly guardando = signal(false);

  /** Mensaje debajo de los botones: rojo si es error, azul si es éxito. */
  protected readonly aviso = signal<string | null>(null);
  protected readonly avisoEsError = signal(true);

  /** Fecha de hoy: es el máximo permitido (no se pasa lista de días futuros). */
  protected readonly hoy = fechaIso();

  // Contadores de las tarjetas de abajo: se recalculan solos cuando cambian los estados.
  protected readonly presentes = computed(() => this.contar('Presente'));
  protected readonly faltas = computed(() => this.contar('Falta'));
  protected readonly retardos = computed(() => this.contar('Retardo'));
  protected readonly total = computed(() => this.alumnos().length);

  protected readonly form = this.fb.group({
    fecha: [this.hoy, [Validators.required]],
    idGrupo: [0, [Validators.min(1)]]
  });

  constructor() {
    // Al elegir otro grupo se cargan sus alumnos.
    this.form.controls.idGrupo.valueChanges.subscribe((id) => this.cargarAlumnos(id));

    this.consultas.grupos().subscribe({
      next: (gs) => {
        this.grupos.set(gs);
        if (gs.length === 1) this.form.controls.idGrupo.setValue(gs[0].idGrupo);
      },
      error: (e: HttpErrorResponse) => this.mostrarError(this.textoError(e))
    });
  }

  /** Texto del selector de grupo: "5° A". */
  protected etiquetaGrupo(g: GrupoOpcion): string {
    return `${g.grado}° ${g.nombre}`;
  }

  /** Cambia el estado de un alumno (lo llama cada botón de radio). */
  protected marcar(indice: number, estado: EstadoAsistencia): void {
    this.estados.update((lista) => lista.map((e, i) => (i === indice ? estado : e)));
  }

  /** Valida y envía el pase de lista de todo el grupo. */
  protected guardar(): void {
    this.form.markAllAsTouched();
    const v = this.form.getRawValue();

    if (this.form.invalid) {
      this.mostrarError('Selecciona la fecha y el grupo.');
      return;
    }
    if (v.fecha > this.hoy) {
      this.mostrarError('No se puede pasar lista de una fecha futura.');
      return;
    }
    if (this.alumnos().length === 0) {
      this.mostrarError('Este grupo no tiene alumnos.');
      return;
    }

    this.aviso.set(null);
    this.guardando.set(true);

    const datos: NuevaAsistencia = {
      fecha: v.fecha,
      idGrupo: Number(v.idGrupo),
      registros: this.alumnos().map((a, i) => ({ idAlumno: a.idAlumno, estado: this.estados()[i] }))
    };

    this.api.guardar(datos).subscribe({
      next: () => {
        this.guardando.set(false);
        this.mostrarExito('Asistencia guardada.');
      },
      error: (e: HttpErrorResponse) => {
        this.guardando.set(false);
        this.mostrarError(this.textoError(e));
      }
    });
  }

  /** Vuelve a marcar "Presente" a todos. */
  protected limpiar(): void {
    this.estados.set(this.alumnos().map(() => 'Presente'));
    this.aviso.set(null);
  }

  /** Regresa al menú del Profesor. */
  protected cancelar(): void {
    this.router.navigate(['/profesor']);
  }

  private cargarAlumnos(idGrupo: number): void {
    this.alumnos.set([]);
    this.estados.set([]);
    if (!idGrupo) return;

    this.consultas.alumnos(idGrupo).subscribe({
      next: (l) => {
        this.alumnos.set(l);
        this.estados.set(l.map(() => 'Presente'));
      },
      error: (e: HttpErrorResponse) => this.mostrarError(this.textoError(e))
    });
  }

  private contar(estado: EstadoAsistencia): number {
    return this.estados().filter((e) => e === estado).length;
  }

  private mostrarError(texto: string): void {
    this.avisoEsError.set(true);
    this.aviso.set(texto);
  }

  private mostrarExito(texto: string): void {
    this.avisoEsError.set(false);
    this.aviso.set(texto);
  }

  /** Convierte el error HTTP en un texto corto para el usuario. */
  private textoError(e: HttpErrorResponse): string {
    if (e.status === 0) return 'No hay conexión con el servidor. Verifica que la API esté corriendo.';
    if (e.status === 400 && e.error?.detail) return e.error.detail;
    return e.error?.title ?? 'No se pudo completar la operación.';
  }
}
