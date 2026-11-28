import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import {
  FormArray,
  FormControl,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';

import { fechaIso } from '../../shared/utils/fecha-iso';
import { AlumnoLista } from './models/alumno-lista.model';
import { AsignaturaOpcion } from './models/asignatura-opcion.model';
import { GrupoOpcion } from './models/grupo-opcion.model';
import { NuevoTrabajo } from './models/nuevo-trabajo.model';
import { TipoTrabajo } from './models/tipo-trabajo.model';
import { TrabajoService } from './services/trabajo.service';

/** Textos que cambian según se registre una actividad o un examen. */
interface Textos {
  titulo: string;
  etiquetaFecha: string;
  etiquetaNombre: string;
  ejemploNombre: string;
  botonGuardar: string;
  mensajeGuardado: string;
}

const TEXTOS: Record<TipoTrabajo, Textos> = {
  Actividad: {
    titulo: 'Datos de la actividad',
    etiquetaFecha: 'Fecha de la actividad',
    etiquetaNombre: 'Nombre de la actividad',
    ejemploNombre: 'Ej. Sumas',
    botonGuardar: 'Guardar actividad',
    mensajeGuardado: 'Actividad guardada.'
  },
  Examen: {
    titulo: 'Datos del examen',
    etiquetaFecha: 'Fecha del examen',
    etiquetaNombre: 'Nombre del examen',
    ejemploNombre: 'Ej. Parcial 1',
    botonGuardar: 'Guardar examen',
    mensajeGuardado: 'Examen guardado.'
  }
};

/**
 * ViewModel de "Registro de actividades" y "Registro de exámenes" (MVVM).
 * Una sola pantalla sirve a los dos flujos: la ruta indica el tipo con data: { tipo }.
 * - View: registro-trabajo.html.   - ViewModel: esta clase.
 * - Model: las interfaces de /models y TrabajoService.
 */
@Component({
  selector: 'app-registro-trabajo',
  imports: [ReactiveFormsModule],
  templateUrl: './registro-trabajo.html',
  styleUrl: './registro-trabajo.css'
})
export class RegistroTrabajo {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly api = inject(TrabajoService);
  private readonly router = inject(Router);
  private readonly ruta = inject(ActivatedRoute);

  /** Tipo de trabajo de esta pantalla, leído de la ruta (por omisión, actividad). */
  protected readonly tipo: TipoTrabajo =
    (this.ruta.snapshot.data['tipo'] as TipoTrabajo | undefined) ?? 'Actividad';
  protected readonly textos = TEXTOS[this.tipo];

  protected readonly grupos = signal<GrupoOpcion[]>([]);
  protected readonly asignaturas = signal<AsignaturaOpcion[]>([]);
  protected readonly alumnos = signal<AlumnoLista[]>([]);
  protected readonly guardando = signal(false);

  /** Mensaje debajo de los botones: rojo si es error, azul si es éxito. */
  protected readonly aviso = signal<string | null>(null);
  protected readonly avisoEsError = signal(true);

  /** Calificación de cada alumno: un control por fila, en el mismo orden que alumnos(). */
  protected readonly calificaciones = new FormArray<FormControl<number | null>>([]);

  protected readonly form = this.fb.group({
    fecha: [fechaIso(), [Validators.required]],
    idGrupo: [0, [Validators.min(1)]],
    idAsignatura: [0, [Validators.min(1)]],
    nombre: ['', [Validators.required, Validators.maxLength(40)]]
  });

  constructor() {
    // Al elegir otro grupo se cargan sus materias y sus alumnos.
    this.form.controls.idGrupo.valueChanges.subscribe((id) => this.cambiarGrupo(id));

    this.api.grupos().subscribe({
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

  /** Nombre de la materia elegida (se muestra sobre la tabla). */
  protected nombreMateria(): string {
    const id = this.form.controls.idAsignatura.value;
    return this.asignaturas().find((a) => a.idAsig === id)?.nombre ?? '—';
  }

  /** Mensaje de error de un campo del formulario, o null si no hay que mostrarlo. */
  protected mensaje(campo: 'fecha' | 'idGrupo' | 'idAsignatura' | 'nombre'): string | null {
    const c = this.form.controls[campo];
    if (!(c.touched || c.dirty) || !c.errors) return null;
    if (c.errors['required']) return 'Campo obligatorio.';
    if (c.errors['min']) return campo === 'idGrupo' ? 'Selecciona un grupo.' : 'Selecciona una materia.';
    if (c.errors['maxlength']) return `Máximo ${c.errors['maxlength'].requiredLength} caracteres.`;
    return 'Dato inválido.';
  }

  /** Indica si la calificación de una fila está mal (vacía o fuera de 0 a 10). */
  protected calificacionInvalida(indice: number): boolean {
    const c = this.calificaciones.at(indice);
    return c.invalid && (c.touched || c.dirty);
  }

  /** Valida en pantalla y, si todo está bien, envía el trabajo con todas las calificaciones. */
  protected guardar(): void {
    this.form.markAllAsTouched();
    this.calificaciones.markAllAsTouched();

    if (this.form.invalid) {
      this.mostrarError('Revisa los campos marcados en rojo.');
      return;
    }
    if (this.alumnos().length === 0) {
      this.mostrarError('Este grupo no tiene alumnos que calificar.');
      return;
    }
    if (this.calificaciones.invalid) {
      this.mostrarError('Captura una calificación de 0 a 10 para cada alumno.');
      return;
    }

    this.aviso.set(null);
    this.guardando.set(true);

    const v = this.form.getRawValue();
    const datos: NuevoTrabajo = {
      tipo: this.tipo,
      idAsignatura: Number(v.idAsignatura),
      fecha: v.fecha,
      nombre: v.nombre.trim(),
      calificaciones: this.alumnos().map((a, i) => ({
        idAlumno: a.idAlumno,
        calificacion: Number(this.calificaciones.at(i).value)
      }))
    };

    this.api.guardar(datos).subscribe({
      next: () => {
        this.guardando.set(false);
        this.limpiar();
        this.mostrarExito(this.textos.mensajeGuardado);
      },
      error: (e: HttpErrorResponse) => {
        this.guardando.set(false);
        this.mostrarError(this.textoError(e));
      }
    });
  }

  /** Vacía nombre y calificaciones; conserva fecha, grupo y materia para capturar el siguiente. */
  protected limpiar(): void {
    this.form.controls.nombre.reset('');
    this.calificaciones.controls.forEach((c) => c.reset(null));
    this.aviso.set(null);
  }

  /** Regresa al menú del Profesor. */
  protected cancelar(): void {
    this.router.navigate(['/profesor']);
  }

  /** Carga materias y alumnos del grupo elegido y reinicia la captura. */
  private cambiarGrupo(idGrupo: number): void {
    this.form.controls.idAsignatura.setValue(0);
    this.asignaturas.set([]);
    this.alumnos.set([]);
    this.calificaciones.clear();
    if (!idGrupo) return;

    this.api.asignaturas(idGrupo).subscribe({
      next: (l) => this.asignaturas.set(l),
      error: (e: HttpErrorResponse) => this.mostrarError(this.textoError(e))
    });

    this.api.alumnos(idGrupo).subscribe({
      next: (l) => {
        this.alumnos.set(l);
        // Un control de calificación por alumno: obligatorio y entre 0 y 10.
        this.calificaciones.clear();
        l.forEach(() =>
          this.calificaciones.push(
            new FormControl<number | null>(null, [Validators.required, Validators.min(0), Validators.max(10)])
          )
        );
      },
      error: (e: HttpErrorResponse) => this.mostrarError(this.textoError(e))
    });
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
