import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';

import { Asignatura } from './models/asignatura.model';
import { GrupoOpcion } from './models/grupo-opcion.model';
import { NuevaAsignatura } from './models/nueva-asignatura.model';
import { AsignaturaService } from './services/asignatura.service';

/**
 * ViewModel de la pantalla "Registrar asignatura" (MVVM).
 * - View: registrar-asignatura.html (solo pinta y delega eventos).
 * - ViewModel: esta clase (estado en signals y acciones).
 * - Model: las interfaces de /models y AsignaturaService.
 */
@Component({
  selector: 'app-registrar-asignatura',
  imports: [ReactiveFormsModule],
  templateUrl: './registrar-asignatura.html',
  styleUrl: './registrar-asignatura.css'
})
export class RegistrarAsignatura {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly api = inject(AsignaturaService);
  private readonly router = inject(Router);

  /** Grupos del profesor (opciones del selector). */
  protected readonly grupos = signal<GrupoOpcion[]>([]);

  /** Asignaturas ya registradas del grupo elegido (tabla de la derecha). */
  protected readonly asignaturas = signal<Asignatura[]>([]);

  /** Suma de los tres porcentajes; se muestra para que el usuario vea cuánto lleva. */
  protected readonly suma = signal(0);

  protected readonly guardando = signal(false);

  /** Mensaje de error (rojo) o de éxito (azul) debajo de los botones. */
  protected readonly aviso = signal<string | null>(null);
  protected readonly avisoEsError = signal(true);

  protected readonly form = this.fb.group({
    idGrupo: [0, [Validators.min(1)]],
    nombre: ['', [Validators.required, Validators.maxLength(40)]],
    pctActividades: [null as number | null, [Validators.required, Validators.min(0), Validators.max(100)]],
    pctExamenes: [null as number | null, [Validators.required, Validators.min(0), Validators.max(100)]],
    pctAsistencia: [null as number | null, [Validators.required, Validators.min(0), Validators.max(100)]]
  });

  constructor() {
    // Cada cambio del formulario recalcula la suma de porcentajes.
    this.form.valueChanges.subscribe(() => this.suma.set(this.calcularSuma()));

    // Al elegir otro grupo se recarga la tabla de asignaturas.
    this.form.controls.idGrupo.valueChanges.subscribe((id) => this.cargarLista(id));

    this.api.grupos().subscribe({
      next: (gs) => {
        this.grupos.set(gs);
        if (gs.length === 1) this.form.controls.idGrupo.setValue(gs[0].idGrupo);
      },
      error: (e: HttpErrorResponse) => this.mostrarError(this.textoError(e))
    });
  }

  /** Texto del selector: "5° A". */
  protected etiquetaGrupo(g: GrupoOpcion): string {
    return `${g.grado}° ${g.nombre}`;
  }

  /** Mensaje de error de un campo, o null si no hay que mostrarlo todavía. */
  protected mensaje(campo: string): string | null {
    const c = this.form.get(campo);
    if (!c || !(c.touched || c.dirty) || !c.errors) return null;
    if (c.errors['required']) return 'Campo obligatorio.';
    if (c.errors['min'] && campo === 'idGrupo') return 'Selecciona un grupo.';
    if (c.errors['min'] || c.errors['max']) return 'Escribe un número entre 0 y 100.';
    if (c.errors['maxlength']) return `Máximo ${c.errors['maxlength'].requiredLength} caracteres.`;
    return 'Dato inválido.';
  }

  /** Valida en pantalla y, si todo está bien, envía la asignatura a la API. */
  protected guardar(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      this.mostrarError('Revisa los campos marcados en rojo.');
      return;
    }
    if (this.calcularSuma() !== 100) {
      this.mostrarError(`Los porcentajes deben sumar 100 (ahora suman ${this.calcularSuma()}).`);
      return;
    }

    this.aviso.set(null);
    this.guardando.set(true);

    const v = this.form.getRawValue();
    const datos: NuevaAsignatura = {
      idGrupo: Number(v.idGrupo),
      nombre: v.nombre.trim(),
      pctActividades: Number(v.pctActividades),
      pctExamenes: Number(v.pctExamenes),
      pctAsistencia: Number(v.pctAsistencia)
    };

    this.api.registrar(datos).subscribe({
      next: (creada) => {
        this.guardando.set(false);
        this.asignaturas.update((lista) =>
          [...lista, creada].sort((a, b) => a.nombre.localeCompare(b.nombre, 'es')));
        this.limpiar();
        this.mostrarExito(`Asignatura "${creada.nombre}" registrada.`);
      },
      error: (e: HttpErrorResponse) => {
        this.guardando.set(false);
        this.mostrarError(this.textoError(e));
      }
    });
  }

  /** Vacía el formulario pero conserva el grupo elegido. */
   /** Vacía el formulario pero conserva el grupo elegido (y la tabla de la derecha). */
  protected limpiar(): void {
    const grupo = this.form.controls.idGrupo.value;
    this.form.reset(
      { idGrupo: grupo, nombre: '', pctActividades: null, pctExamenes: null, pctAsistencia: null },
      { emitEvent: false }
    );
    this.suma.set(0);
    this.aviso.set(null);
  }

  /** Regresa al menú del Profesor. */
  protected cancelar(): void {
    this.router.navigate(['/profesor']);
  }

  private calcularSuma(): number {
    const v = this.form.getRawValue();
    return (Number(v.pctActividades) || 0) + (Number(v.pctExamenes) || 0) + (Number(v.pctAsistencia) || 0);
  }

  private cargarLista(idGrupo: number): void {
    if (!idGrupo) {
      this.asignaturas.set([]);
      return;
    }
    this.api.listar(idGrupo).subscribe({
      next: (l) => this.asignaturas.set(l),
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

  /**
   * Convierte el error HTTP en un texto para el usuario.
   * El middleware de la API responde ProblemDetails: "detail" trae los mensajes de
   * validación (400) y "title" el motivo de los 403/409.
   */
  private textoError(e: HttpErrorResponse): string {
    if (e.status === 0) return 'No hay conexión con el servidor. Verifica que la API esté corriendo.';
    if (e.status === 400 && e.error?.detail) return e.error.detail;
    return e.error?.title ?? 'No se pudo completar la operación.';
  }
}
