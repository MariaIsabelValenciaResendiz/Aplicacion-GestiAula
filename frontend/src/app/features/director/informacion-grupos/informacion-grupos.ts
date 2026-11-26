import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { CicloOpcion } from './models/ciclo-opcion.model';
import { GrupoOpcion } from './models/grupo-opcion.model';
import { AlumnoCalificaciones, InformacionGrupo, MateriaGrupo } from './models/informacion-grupo.model';
import { InformacionGruposService } from './services/informacion-grupos.service';

/** Siempre hay 5 bimestres. */
const BIMESTRES = 5;

/** Fila ya preparada para la tabla: el alumno y sus calificaciones en el orden de las materias. */
interface FilaAlumno {
  idAlumno: number;
  numeroLista: number;
  nombre: string;

  // Una entrada por materia, cada una con sus 5 bimestres.
  materias: (number | null)[][];
}

/**
 * ViewModel (MVVM) de la pantalla Información de grupos del Director.
 * Listas en cascada (Ciclo → Grupo) y tabla de calificaciones por bimestre del grupo elegido.
 */
@Component({
  selector: 'app-informacion-grupos',
  imports: [ReactiveFormsModule],
  templateUrl: './informacion-grupos.html',
  styleUrl: './informacion-grupos.css',
})
export class InformacionGrupos {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly servicio = inject(InformacionGruposService);
  private readonly router = inject(Router);

  /** Encabezados de los bimestres: B1 … B5. */
  protected readonly bimestres = Array.from({ length: BIMESTRES }, (_, i) => `B${i + 1}`);

  // Estado de la pantalla. Son signals: al cambiar, Angular redibuja la vista.
  protected readonly ciclos = signal<CicloOpcion[]>([]);
  protected readonly grupos = signal<GrupoOpcion[]>([]);
  protected readonly informacion = signal<InformacionGrupo | null>(null);

  protected readonly cargandoGrupos = signal(false);
  protected readonly cargandoInformacion = signal(false);

  /** Mensaje de error (rojo). */
  protected readonly aviso = signal<string | null>(null);

  /** Listas desplegables. 0 = nada elegido. */
  protected readonly form = this.fb.group({
    cicloId: [0],
    grupoId: [{ value: 0, disabled: true }], // se habilita al elegir un ciclo con grupos
  });

  /** Materias del grupo (columnas). */
  protected readonly materias = computed<MateriaGrupo[]>(() => this.informacion()?.materias ?? []);

  /** Filas de la tabla, ya ordenadas por número de lista. */
  protected readonly filas = computed<FilaAlumno[]>(() => {
    const info = this.informacion();
    if (!info) return [];
    return [...info.alumnos]
      .sort((a, b) => a.numeroLista - b.numeroLista)
      .map((a) => ({
        idAlumno: a.idAlumno,
        numeroLista: a.numeroLista,
        nombre: a.nombre,
        materias: info.materias.map((m, i) => this.bimestresDe(a, m, i)),
      }));
  });

  /** true cuando ya llegó la información pero no hay materias o no hay alumnos. */
  protected readonly sinDatos = computed(() => {
    const info = this.informacion();
    return !!info && (info.materias.length === 0 || info.alumnos.length === 0);
  });

  constructor() {
    // Al cambiar de ciclo se vacía el grupo y se piden los grupos de ese ciclo.
    this.form.controls.cicloId.valueChanges.subscribe((id) => this.cargarGrupos(id));

    // Al cambiar de grupo se pide su información (si no hay grupo elegido, no se pide nada).
    this.form.controls.grupoId.valueChanges.subscribe((id) => this.cargarInformacion(id));

    this.servicio.ciclos().subscribe({
      next: (l) => {
        this.ciclos.set(l);
        // Si hay un ciclo en curso, se elige solo.
        const enCurso = l.find((c) => c.estado === 'EnCurso');
        if (enCurso) this.form.controls.cicloId.setValue(enCurso.id);
      },
      error: (e: HttpErrorResponse) => this.aviso.set(this.textoError(e)),
    });
  }

  /** Texto del grupo: "5° A". */
  protected etiquetaGrupo(g: GrupoOpcion): string {
    return `${g.grado}° ${g.nombre}`;
  }

  /** Calificación para la tabla: null se muestra como "—". */
  protected mostrar(valor: number | null): string {
    return valor === null || valor === undefined ? '—' : String(valor);
  }

  protected regresar(): void {
    this.router.navigate(['/director']);
  }

  private cargarGrupos(cicloId: number): void {
    this.grupos.set([]);
    this.informacion.set(null);
    this.aviso.set(null);
    this.form.controls.grupoId.setValue(0, { emitEvent: false });
    this.form.controls.grupoId.disable({ emitEvent: false }); // se habilita cuando llegan los grupos
    this.cargandoGrupos.set(false);
    this.cargandoInformacion.set(false);
    if (!cicloId) return;

    this.cargandoGrupos.set(true);
    this.servicio.grupos(cicloId).subscribe({
      next: (l) => {
        if (this.form.controls.cicloId.value !== cicloId) return; // ya se eligió otro ciclo
        this.cargandoGrupos.set(false);
        this.grupos.set(l);
        if (l.length) this.form.controls.grupoId.enable({ emitEvent: false });
        // Si el ciclo tiene un solo grupo, se elige solo.
        if (l.length === 1) this.form.controls.grupoId.setValue(l[0].id);
      },
      error: (e: HttpErrorResponse) => {
        this.cargandoGrupos.set(false);
        this.aviso.set(this.textoError(e));
      },
    });
  }

  private cargarInformacion(grupoId: number): void {
    this.informacion.set(null);
    this.aviso.set(null);
    this.cargandoInformacion.set(false);
    if (!grupoId) return;

    this.cargandoInformacion.set(true);
    this.servicio.informacion(grupoId).subscribe({
      next: (info) => {
        if (this.form.controls.grupoId.value !== grupoId) return; // ya se eligió otro grupo
        this.cargandoInformacion.set(false);
        this.informacion.set(info);
      },
      error: (e: HttpErrorResponse) => {
        this.cargandoInformacion.set(false);
        this.aviso.set(this.textoError(e));
      },
    });
  }

  /**
   * Los 5 bimestres de un alumno en una materia. La API los manda en el mismo orden que
   * "materias"; por seguridad se busca primero por idAsignatura y, si falta, quedan en "—".
   */
  private bimestresDe(a: AlumnoCalificaciones, m: MateriaGrupo, i: number): (number | null)[] {
    const c = a.calificaciones.find((x) => x.idAsignatura === m.idAsignatura) ?? a.calificaciones[i];
    return Array.from({ length: BIMESTRES }, (_, b) => c?.bimestres[b] ?? null);
  }

  /** La API responde {title, status, detail}: al usuario se le muestra "detail". */
  private textoError(e: HttpErrorResponse): string {
    if (e.status === 0) return 'No hay conexión con el servidor. Verifica que la API esté corriendo.';
    return e.error?.detail ?? e.error?.title ?? 'No se pudo completar la operación.';
  }
}
