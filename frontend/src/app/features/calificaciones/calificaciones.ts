import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';

import { AsignaturaOpcion } from '../../shared/models/asignatura-opcion.model';
import { GrupoOpcion } from '../../shared/models/grupo-opcion.model';
import { ConsultasGrupoService } from '../../shared/services/consultas-grupo.service';
import { ReporteCalificaciones } from './models/reporte-calificaciones.model';
import { CalificacionesService } from './services/calificaciones.service';

/**
 * ViewModel de "Calificaciones" + "Buscar alumno" (MVVM).
 * - View: calificaciones.html.   - ViewModel: esta clase.
 * - Model: las interfaces de /models y los servicios.
 * "Generar reporte" pide al servidor el reporte; "Buscar alumno" filtra las filas ya cargadas.
 */
@Component({
  selector: 'app-calificaciones',
  imports: [ReactiveFormsModule],
  templateUrl: './calificaciones.html',
  styleUrl: './calificaciones.css'
})
export class Calificaciones {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly consultas = inject(ConsultasGrupoService);
  private readonly api = inject(CalificacionesService);
  private readonly router = inject(Router);

  protected readonly grupos = signal<GrupoOpcion[]>([]);
  protected readonly asignaturas = signal<AsignaturaOpcion[]>([]);
  protected readonly reporte = signal<ReporteCalificaciones | null>(null);
  protected readonly cargando = signal(false);
  protected readonly aviso = signal<string | null>(null);

  /** Texto escrito en "Buscar alumno". */
  protected readonly busqueda = signal('');

  /** Grado elegido en el selector (para filtrar los grupos de ese grado). */
  private readonly gradoElegido = signal('');

  /** Periodos del selector: 0 = todo el ciclo, 1 a 5 = bimestre. */
  protected readonly periodos = [
    { valor: 0, texto: 'Todo el ciclo' },
    { valor: 1, texto: 'Bimestre 1' },
    { valor: 2, texto: 'Bimestre 2' },
    { valor: 3, texto: 'Bimestre 3' },
    { valor: 4, texto: 'Bimestre 4' },
    { valor: 5, texto: 'Bimestre 5' }
  ];

  /** Grados distintos de los grupos del profesor. */
  protected readonly grados = computed(() =>
    [...new Set(this.grupos().map((g) => g.grado))].sort()
  );

  /** Grupos (letras) del grado elegido. */
  protected readonly gruposDelGrado = computed(() =>
    this.grupos().filter((g) => g.grado === this.gradoElegido())
  );

  /** Filas visibles: todas, o solo las que coinciden con "Buscar alumno" (sin acentos ni mayúsculas). */
  protected readonly filas = computed(() => {
    const r = this.reporte();
    if (!r) return [];
    const q = this.normalizar(this.busqueda());
    return q ? r.filas.filter((f) => this.normalizar(f.nombre).includes(q)) : r.filas;
  });

  protected readonly form = this.fb.group({
    grado: ['', [Validators.required]],
    idGrupo: [0, [Validators.min(1)]],
    idAsignatura: [0, [Validators.min(1)]],
    periodo: [0]
  });

  constructor() {
    // Cada filtro reinicia a los que dependen de él y borra el reporte anterior.
    this.form.controls.grado.valueChanges.subscribe((g) => {
      this.gradoElegido.set(g);
      this.form.controls.idGrupo.setValue(0);
    });
    this.form.controls.idGrupo.valueChanges.subscribe((id) => this.cambiarGrupo(id));
    this.form.controls.idAsignatura.valueChanges.subscribe(() => this.limpiarReporte());
    this.form.controls.periodo.valueChanges.subscribe(() => this.limpiarReporte());

    this.consultas.grupos().subscribe({
      next: (gs) => {
        this.grupos.set(gs);
        // Si solo hay un grado, se elige solo.
        if (this.grados().length === 1) this.form.controls.grado.setValue(this.grados()[0]);
      },
      error: (e: HttpErrorResponse) => this.aviso.set(this.textoError(e))
    });
  }

  /** Mensaje de error de un filtro, o null si no hay que mostrarlo. */
  protected mensaje(campo: 'grado' | 'idGrupo' | 'idAsignatura'): string | null {
    const c = this.form.controls[campo];
    if (!(c.touched || c.dirty) || !c.errors) return null;
    if (campo === 'grado') return 'Selecciona un grado.';
    return campo === 'idGrupo' ? 'Selecciona un grupo.' : 'Selecciona una materia.';
  }

  /** Pide el reporte al servidor con los filtros elegidos. */
  protected generar(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      this.aviso.set('Elige grado, grupo y materia para generar el reporte.');
      return;
    }

    const v = this.form.getRawValue();
    this.aviso.set(null);
    this.cargando.set(true);
    this.busqueda.set('');

    this.api.reporte(Number(v.idAsignatura), v.periodo || null).subscribe({
      next: (r) => {
        this.cargando.set(false);
        this.reporte.set(r);
      },
      error: (e: HttpErrorResponse) => {
        this.cargando.set(false);
        this.reporte.set(null);
        this.aviso.set(this.textoError(e));
      }
    });
  }

  /** Guarda en la señal lo escrito en "Buscar alumno". */
  protected buscar(texto: string): void {
    this.busqueda.set(texto);
  }

  /** Muestra un número con los decimales indicados, o "—" si no hay dato. */
  protected num(valor: number | null, decimales = 1): string {
    return valor === null || valor === undefined ? '—' : valor.toFixed(decimales);
  }

  /** Convierte yyyy-mm-dd en dd/mm para el texto emergente de cada columna. */
  protected fechaCorta(fecha: string): string {
    const [, m, d] = fecha.split('-');
    return `${d}/${m}`;
  }

  /** Regresa al menú del Profesor. */
  protected regresar(): void {
    this.router.navigate(['/profesor']);
  }

  /** Carga las materias del grupo elegido. */
  private cambiarGrupo(idGrupo: number): void {
    this.form.controls.idAsignatura.setValue(0);
    this.asignaturas.set([]);
    this.limpiarReporte();
    if (!idGrupo) return;

    this.api.asignaturas(idGrupo).subscribe({
      next: (l) => this.asignaturas.set(l),
      error: (e: HttpErrorResponse) => this.aviso.set(this.textoError(e))
    });
  }

  private limpiarReporte(): void {
    this.reporte.set(null);
    this.busqueda.set('');
    this.aviso.set(null);
  }

  /** Quita acentos y mayúsculas para comparar nombres. */
  private normalizar(texto: string): string {
    return texto.normalize('NFD').replace(/[̀-ͯ]/g, '').toLowerCase().trim();
  }

  /** Convierte el error HTTP en un texto corto para el usuario. */
  private textoError(e: HttpErrorResponse): string {
    if (e.status === 0) return 'No hay conexión con el servidor. Verifica que la API esté corriendo.';
    if (e.status === 400 && e.error?.detail) return e.error.detail;
    return e.error?.title ?? 'No se pudo completar la operación.';
  }
}
