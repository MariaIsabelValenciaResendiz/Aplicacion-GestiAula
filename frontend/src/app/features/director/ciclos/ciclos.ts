import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import {
  AbstractControl,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { Router } from '@angular/router';
import { debounceTime } from 'rxjs';

import { formatearFecha } from '../../../shared/utils/formatear-fecha';
import { Ciclo } from './models/ciclo.model';
import { CicloLista } from './models/ciclo-lista.model';
import { DocenteOpcion } from './models/docente-opcion.model';
import { ESTADOS_CICLO, EstadoCiclo } from './models/estado-ciclo.model';
import { GrupoCiclo } from './models/grupo-ciclo.model';
import { NuevoCiclo } from './models/nuevo-ciclo.model';
import { CiclosService } from './services/ciclos.service';

/** Nombre del ciclo: dos años separados por guion, ej. 2026-2027. */
const NOMBRE_CICLO = /^\d{4}-\d{4}$/;

/** Acciones que piden confirmación. */
type AccionCiclo = 'iniciar' | 'finalizar';

/** Los años del nombre deben ser consecutivos (2026-2027 sí, 2026-2028 no). */
function aniosConsecutivos(control: AbstractControl): ValidationErrors | null {
  const valor = (control.value as string).trim();
  if (!NOMBRE_CICLO.test(valor)) return null; // de eso se encarga Validators.pattern
  const [inicio, fin] = valor.split('-').map(Number);
  return fin === inicio + 1 ? null : { noConsecutivos: true };
}

/** La fecha de fin debe ser posterior a la de inicio. Se valida sobre el grupo completo. */
function fechasEnOrden(grupo: AbstractControl): ValidationErrors | null {
  const inicio = grupo.get('fechaInicio')?.value as string;
  const fin = grupo.get('fechaFin')?.value as string;
  if (!inicio || !fin) return null;
  return fin > inicio ? null : { fechasInvertidas: true }; // aaaa-mm-dd se compara como texto
}

/**
 * ViewModel (MVVM) de la pantalla Ciclos escolares del Director.
 * Lista con filtros, crear, modificar fechas y descripción, iniciar y finalizar,
 * y la asignación de docentes por grupo del ciclo abierto.
 */
@Component({
  selector: 'app-ciclos',
  imports: [ReactiveFormsModule],
  templateUrl: './ciclos.html',
  styleUrl: './ciclos.css',
})
export class Ciclos {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly servicio = inject(CiclosService);
  private readonly router = inject(Router);

  protected readonly estados = ESTADOS_CICLO;

  // Estado de la pantalla.
  protected readonly ciclos = signal<CicloLista[]>([]);

  /** Ciclo abierto en el panel derecho. */
  protected readonly seleccionado = signal<Ciclo | null>(null);

  /** true: el panel derecho muestra el formulario de ciclo nuevo. */
  protected readonly creando = signal(false);

  protected readonly guardando = signal(false);

  /** Acción esperando confirmación en la ventana (iniciar o finalizar). */
  protected readonly confirmar = signal<AccionCiclo | null>(null);

  /** Grupos del ciclo abierto con su docente (tabla de asignación). */
  protected readonly grupos = signal<GrupoCiclo[]>([]);

  /** Docentes activos: opciones de la lista desplegable de cada grupo. */
  protected readonly docentes = signal<DocenteOpcion[]>([]);

  /** Docente elegido en la lista de cada grupo, aún sin guardar (id del grupo → id del docente). */
  protected readonly seleccion = signal<Record<number, number>>({});

  /** Grupo cuya asignación se está guardando (para bloquear su palomita). */
  protected readonly asignandoGrupo = signal<number | null>(null);

  /** Mensaje de error (rojo) o de éxito (azul). */
  protected readonly aviso = signal<string | null>(null);
  protected readonly avisoEsError = signal(true);

  /** Filtros de la lista. */
  protected readonly filtros = this.fb.group({
    busqueda: [''],
    estado: ['' as EstadoCiclo | ''],
  });

  /** Formulario de ciclo nuevo. */
  protected readonly formNuevo = this.fb.group(
    {
      nombre: ['', [Validators.required, Validators.pattern(NOMBRE_CICLO), aniosConsecutivos]],
      fechaInicio: ['', [Validators.required]],
      fechaFin: ['', [Validators.required]],
      descripcion: ['', [Validators.maxLength(200)]],
      copiarGruposDelCicloAnterior: [true],
    },
    { validators: fechasEnOrden },
  );

  /** Formulario para modificar fechas y descripción del ciclo abierto. */
  protected readonly formEdicion = this.fb.group(
    {
      fechaInicio: ['', [Validators.required]],
      fechaFin: ['', [Validators.required]],
      descripcion: ['', [Validators.maxLength(200)]],
    },
    { validators: fechasEnOrden },
  );

  constructor() {
    // Al escribir en la búsqueda o cambiar el estado se recarga la lista (con una pausa corta al teclear).
    this.filtros.valueChanges.pipe(debounceTime(300)).subscribe(() => this.cargarLista());
    this.cargarLista();

    // Los docentes activos se piden una sola vez: sirven para cualquier ciclo.
    this.servicio.docentesActivos().subscribe({
      next: (l) => this.docentes.set(l),
      error: (e: HttpErrorResponse) => this.mostrarError(this.textoError(e)),
    });
  }

  protected textoEstado(estado: EstadoCiclo): string {
    return this.estados.find((e) => e.valor === estado)?.texto ?? estado;
  }

  /** "2026-08-24" → "24-agosto-2026", con la fecha local (sin desfase de zona horaria). */
  protected mostrarFecha(iso: string): string {
    const [anio, mes, dia] = iso.slice(0, 10).split('-').map(Number);
    return formatearFecha(new Date(anio, mes - 1, dia));
  }

  /** Abre el formulario de ciclo nuevo. Propone el nombre siguiente al ciclo más reciente. */
  protected nuevo(): void {
    this.seleccionado.set(null);
    this.grupos.set([]);
    this.aviso.set(null);
    this.formNuevo.reset({
      nombre: this.nombreSugerido(),
      fechaInicio: '',
      fechaFin: '',
      descripcion: '',
      copiarGruposDelCicloAnterior: true,
    });
    this.creando.set(true);
  }

  /** Abre un ciclo de la lista en el panel derecho. */
  protected ver(id: number): void {
    this.creando.set(false);
    this.aviso.set(null);
    this.servicio.detalle(id).subscribe({
      next: (c) => this.abrir(c),
      error: (e: HttpErrorResponse) => this.mostrarError(this.textoError(e)),
    });
    this.cargarGrupos(id);
  }

  protected crear(): void {
    this.formNuevo.markAllAsTouched();
    if (this.formNuevo.invalid) {
      this.mostrarError('Revisa los campos marcados en rojo.');
      return;
    }

    const v = this.formNuevo.getRawValue();
    const datos: NuevoCiclo = {
      nombre: v.nombre.trim(),
      fechaInicio: v.fechaInicio,
      fechaFin: v.fechaFin,
      descripcion: v.descripcion.trim(),
      copiarGruposDelCicloAnterior: v.copiarGruposDelCicloAnterior,
    };

    this.aviso.set(null);
    this.guardando.set(true);

    this.servicio.crear(datos).subscribe({
      next: (r) => {
        this.guardando.set(false);
        this.creando.set(false);
        this.cargarLista();
        this.servicio.detalle(r.id).subscribe({
          next: (c) => {
            this.abrir(c);
            this.cargarGrupos(c.id);
            this.mostrarExito(
              `Ciclo ${datos.nombre} creado.` +
                (datos.copiarGruposDelCicloAnterior
                  ? ` Se copiaron ${r.gruposCopiados} grupos del ciclo anterior.`
                  : ''),
            );
          },
          error: (e: HttpErrorResponse) => this.mostrarError(this.textoError(e)),
        });
      },
      error: (e: HttpErrorResponse) => {
        this.guardando.set(false);
        this.mostrarError(this.textoError(e));
      },
    });
  }

  /** Guarda las fechas y la descripción del ciclo abierto. */
  protected guardarCambios(): void {
    const c = this.seleccionado();
    if (!c) return;

    this.formEdicion.markAllAsTouched();
    if (this.formEdicion.invalid) {
      this.mostrarError('Revisa los campos marcados en rojo.');
      return;
    }

    const v = this.formEdicion.getRawValue();
    const datos = { fechaInicio: v.fechaInicio, fechaFin: v.fechaFin, descripcion: v.descripcion.trim() };

    this.aviso.set(null);
    this.guardando.set(true);

    this.servicio.modificar(c.id, datos).subscribe({
      next: () => {
        this.guardando.set(false);
        this.abrir({ ...c, ...datos });
        this.mostrarExito(`Ciclo ${c.nombre} actualizado.`);
        this.cargarLista();
      },
      error: (e: HttpErrorResponse) => {
        this.guardando.set(false);
        this.mostrarError(this.textoError(e));
      },
    });
  }

  /** Regresa el formulario de edición a los datos guardados. */
  protected deshacer(): void {
    const c = this.seleccionado();
    if (c) this.abrir(c);
    this.aviso.set(null);
  }

  /** Ejecuta la acción confirmada en la ventana (iniciar o finalizar). */
  protected ejecutar(): void {
    const c = this.seleccionado();
    const accion = this.confirmar();
    this.confirmar.set(null);
    if (!c || !accion) return;

    this.aviso.set(null);
    this.guardando.set(true);

    const peticion = accion === 'iniciar' ? this.servicio.iniciar(c.id) : this.servicio.finalizar(c.id);
    peticion.subscribe({
      next: () => {
        this.guardando.set(false);
        this.abrir({ ...c, estado: accion === 'iniciar' ? 'EnCurso' : 'Finalizado' });
        this.mostrarExito(`Ciclo ${c.nombre} ${accion === 'iniciar' ? 'iniciado' : 'finalizado'}.`);
        this.cargarLista();
      },
      error: (e: HttpErrorResponse) => {
        this.guardando.set(false);
        this.mostrarError(this.textoError(e));
      },
    });
  }

  protected cerrarPanel(): void {
    this.creando.set(false);
    this.seleccionado.set(null);
    this.grupos.set([]);
    this.aviso.set(null);
  }

  protected cancelar(): void {
    this.router.navigate(['/director']);
  }

  /** Texto del grupo: "5° A". */
  protected etiquetaGrupo(g: GrupoCiclo): string {
    return `${g.grado}° ${g.nombre}`;
  }

  protected nombreDocente(d: DocenteOpcion): string {
    return `${d.nombre} ${d.apellidoPaterno} ${d.apellidoMaterno}`.trim();
  }

  /** Docente que muestra la lista del grupo: lo elegido sin guardar, o el asignado (0 = ninguno). */
  protected eleccion(g: GrupoCiclo): number {
    return this.seleccion()[g.id] ?? g.profesorId ?? 0;
  }

  protected elegirDocente(grupoId: number, valor: string): void {
    this.seleccion.update((s) => ({ ...s, [grupoId]: Number(valor) }));
  }

  /** La palomita se activa solo si se eligió un docente distinto al que ya tiene el grupo. */
  protected puedeAsignar(g: GrupoCiclo): boolean {
    const id = this.eleccion(g);
    return id > 0 && id !== g.profesorId && this.asignandoGrupo() === null;
  }

  /** Guarda el docente elegido para un grupo. */
  protected asignar(g: GrupoCiclo): void {
    const profesorId = this.eleccion(g);
    const docente = this.docentes().find((d) => d.id === profesorId);
    if (!this.puedeAsignar(g) || !docente) return;

    this.aviso.set(null);
    this.asignandoGrupo.set(g.id);

    this.servicio.asignarDocente(g.id, profesorId).subscribe({
      next: () => {
        this.asignandoGrupo.set(null);
        const nombre = this.nombreDocente(docente);
        this.grupos.update((l) => l.map((x) => (x.id === g.id ? { ...x, profesorId, profesor: nombre } : x)));
        this.seleccion.update((s) => {
          const resto = { ...s };
          delete resto[g.id];
          return resto;
        });
        this.mostrarExito(`${nombre} quedó asignado al grupo ${this.etiquetaGrupo(g)}.`);
      },
      error: (e: HttpErrorResponse) => {
        this.asignandoGrupo.set(null);
        this.mostrarError(this.textoError(e));
      },
    });
  }

  /** Mensaje de error de un campo de cualquiera de los dos formularios. */
  protected mensaje(formulario: 'nuevo' | 'edicion', campo: string): string | null {
        const grupo: AbstractControl = formulario === 'nuevo' ? this.formNuevo : this.formEdicion;
    const c = grupo.get(campo);
    if (!c || !(c.touched || c.dirty)) return null;

    if (c.errors?.['required']) return 'Campo obligatorio.';
    if (c.errors?.['pattern']) return 'Escribe dos años separados por guion, ej. 2026-2027.';
    if (c.errors?.['noConsecutivos']) return 'Los años deben ser consecutivos, ej. 2026-2027.';
    if (c.errors?.['maxlength']) return `Máximo ${c.errors['maxlength'].requiredLength} caracteres.`;
    if (campo === 'fechaFin' && grupo.errors?.['fechasInvertidas']) {
      return 'La fecha de fin debe ser posterior a la de inicio.';
    }
    return c.errors ? 'Dato inválido.' : null;
  }

  /** Pone el ciclo en el panel y llena el formulario de edición (bloqueado si está finalizado). */
  private abrir(c: Ciclo): void {
    this.seleccionado.set(c);
    this.formEdicion.reset({
      fechaInicio: c.fechaInicio.slice(0, 10),
      fechaFin: c.fechaFin.slice(0, 10),
      descripcion: c.descripcion ?? '',
    });
    if (c.estado === 'Finalizado') this.formEdicion.disable();
    else this.formEdicion.enable();
  }

  /** Sugerencia para el ciclo nuevo: el que sigue al más reciente (2026-2027 → 2027-2028). */
  private nombreSugerido(): string {
    const anios = this.ciclos()
      .map((c) => Number(c.nombre.slice(0, 4)))
      .filter((a) => !Number.isNaN(a));
    const inicio = anios.length ? Math.max(...anios) + 1 : new Date().getFullYear();
    return `${inicio}-${inicio + 1}`;
  }

  private cargarGrupos(cicloId: number): void {
    this.grupos.set([]);
    this.seleccion.set({});
    this.servicio.grupos(cicloId).subscribe({
      next: (l) => this.grupos.set(l),
      error: (e: HttpErrorResponse) => this.mostrarError(this.textoError(e)),
    });
  }

  private cargarLista(): void {
    const f = this.filtros.getRawValue();
    this.servicio.listar(f.busqueda, f.estado).subscribe({
      next: (l) => this.ciclos.set(l),
      error: (e: HttpErrorResponse) => this.mostrarError(this.textoError(e)),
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

  /** La API responde {title, status, detail}: al usuario se le muestra "detail". */
  private textoError(e: HttpErrorResponse): string {
    if (e.status === 0) return 'No hay conexión con el servidor. Verifica que la API esté corriendo.';
    return e.error?.detail ?? e.error?.title ?? 'No se pudo completar la operación.';
  }
}
