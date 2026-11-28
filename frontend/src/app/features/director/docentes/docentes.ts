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

import { fechaIso } from '../../../shared/utils/fecha-iso';
import { DatosDocente } from './models/datos-docente.model';
import { Docente } from './models/docente.model';
import { DocenteLista } from './models/docente-lista.model';
import { RegistrarDocenteResponse } from './models/registrar-docente-response.model';
import { DocentesService } from './services/docentes.service';

// CURP: 18 letras o números. Teléfono: 10 dígitos. Son las mismas reglas del backend.
const CURP = /^[A-Za-z0-9]{18}$/;
const TELEFONO = /^\d{10}$/;

/** Las tres acciones de la pantalla. */
type Modo = 'registrar' | 'modificar' | 'baja';

/** El docente debe tener 18 años o más el día de hoy. */
function mayorDeEdad(control: AbstractControl): ValidationErrors | null {
  const valor = control.value as string;
  if (!valor) return null;
  const [anio, mes, dia] = valor.split('-').map(Number);
  const hoy = new Date();
  let edad = hoy.getFullYear() - anio;
  const mesHoy = hoy.getMonth() + 1;
  if (mesHoy < mes || (mesHoy === mes && hoy.getDate() < dia)) edad--;
  return edad >= 18 ? null : { menorDeEdad: true };
}

/**
 * ViewModel (MVVM) de la pantalla Docentes del Director.
 * Registrar, modificar y dar de baja docentes. Para hablar con la API usa DocentesService.
 */
@Component({
  selector: 'app-docentes',
  imports: [ReactiveFormsModule],
  templateUrl: './docentes.html',
  styleUrl: './docentes.css',
})
export class Docentes {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly servicio = inject(DocentesService);
  private readonly router = inject(Router);

  // Estado de la pantalla. Son signals: al cambiar, Angular redibuja la vista.
  protected readonly modo = signal<Modo>('registrar');
  protected readonly docentes = signal<DocenteLista[]>([]);
  protected readonly soloActivos = signal(false);

  /** Docente encontrado por expediente (para Modificar y Dar de baja). */
  protected readonly seleccionado = signal<Docente | null>(null);

  protected readonly buscando = signal(false);
  protected readonly guardando = signal(false);
  protected readonly confirmarBaja = signal(false);

  /** Mensaje de error (rojo) o de éxito (azul). */
  protected readonly aviso = signal<string | null>(null);
  protected readonly avisoEsError = signal(true);

  /** Respuesta del registro: abre la ventana con el expediente generado. */
  protected readonly resultado = signal<{ expediente: string; nombre: string } | null>(null);
  protected readonly copiado = signal(false);

  /** Fecha máxima de nacimiento: hoy menos 18 años. */
  protected readonly fechaMaxima = (() => {
    const d = new Date();
    d.setFullYear(d.getFullYear() - 18);
    return fechaIso(d);
  })();

  /** Campo para buscar por expediente. */
  protected readonly busqueda = this.fb.control('', [Validators.required]);

  // Formulario: refleja el JSON que espera la API. La contraseña solo se usa al registrar.
  protected readonly form = this.fb.group({
    nombre: ['', [Validators.required, Validators.maxLength(40)]],
    apellidoPaterno: ['', [Validators.required, Validators.maxLength(25)]],
    apellidoMaterno: ['', [Validators.required, Validators.maxLength(25)]],
    curp: ['', [Validators.required, Validators.pattern(CURP)]],
    fechaNacimiento: ['', [Validators.required, mayorDeEdad]],
    correo: ['', [Validators.required, Validators.email, Validators.maxLength(45)]],
    telefono1: ['', [Validators.required, Validators.pattern(TELEFONO)]],
    telefono2: ['', [Validators.pattern(TELEFONO)]],
    contrasena: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(72)]],
  });

  constructor() {
    this.cargarLista();
  }

  /** Cambia de pestaña y deja la pantalla en blanco. */
  protected cambiarModo(modo: Modo): void {
    this.modo.set(modo);
    this.seleccionado.set(null);
    this.busqueda.reset('');
    this.form.reset();
    this.aviso.set(null);

    // La contraseña solo se pide al registrar; deshabilitada no cuenta para validar.
    if (modo === 'registrar') this.form.controls.contrasena.enable();
    else this.form.controls.contrasena.disable();
  }

  /** Atajo desde la tabla: abre Modificar o Dar de baja con ese docente ya cargado. */
  protected elegir(d: DocenteLista, modo: Modo): void {
    this.cambiarModo(modo);
    this.busqueda.setValue(d.expediente);
    this.buscar();
  }

  protected cambiarSoloActivos(valor: boolean): void {
    this.soloActivos.set(valor);
    this.cargarLista();
  }

  /** Busca por expediente y, en Modificar, llena el formulario. */
  protected buscar(): void {
    const expediente = this.busqueda.value.trim();
    if (!expediente) {
      this.busqueda.markAsTouched();
      this.mostrarError('Escribe el expediente del docente.');
      return;
    }

    this.aviso.set(null);
    this.seleccionado.set(null);
    this.buscando.set(true);

    this.servicio.buscar(expediente).subscribe({
      next: (d) => {
        this.buscando.set(false);
        this.seleccionado.set(d);
        if (this.modo() === 'modificar') this.llenarFormulario(d);
      },
      error: (e: HttpErrorResponse) => {
        this.buscando.set(false);
        this.mostrarError(
          e.status === 404 && !e.error?.detail
            ? `No existe un docente con el expediente ${expediente}.`
            : this.textoError(e),
        );
      },
    });
  }

  // Texto de error de un campo, solo si ya fue tocado.
  protected mensaje(campo: string): string | null {
    const c = this.form.get(campo);
    if (!c || !(c.touched || c.dirty) || !c.errors) return null;

    if (c.errors['required']) return 'Campo obligatorio.';
    if (c.errors['maxlength']) return `Máximo ${c.errors['maxlength'].requiredLength} caracteres.`;
    if (c.errors['minlength']) return `Mínimo ${c.errors['minlength'].requiredLength} caracteres.`;
    if (c.errors['email']) return 'Escribe un correo válido.';
    if (c.errors['menorDeEdad']) return 'El docente debe ser mayor de edad.';
    if (c.errors['pattern']) {
      return campo === 'curp'
        ? 'El CURP debe tener 18 caracteres (letras y números).'
        : 'El teléfono debe tener 10 dígitos.';
    }
    return 'Dato inválido.';
  }

  /** Registra o modifica, según la pestaña. */
  protected guardar(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      this.mostrarError('Revisa los campos marcados en rojo.');
      return;
    }

    this.aviso.set(null);
    this.guardando.set(true);

    if (this.modo() === 'registrar') this.registrar();
    else this.modificar();
  }

  /** En Registrar deja todo en blanco; en Modificar regresa a los datos guardados. */
  protected limpiar(): void {
    const d = this.seleccionado();
    if (this.modo() === 'modificar' && d) this.llenarFormulario(d);
    else this.form.reset();
    this.aviso.set(null);
  }

  /** Confirma la baja en la ventana y la envía. */
  protected darDeBaja(): void {
    const d = this.seleccionado();
    if (!d) return;

    this.confirmarBaja.set(false);
    this.guardando.set(true);

    this.servicio.darDeBaja(d.id).subscribe({
      next: () => {
        this.guardando.set(false);
        this.seleccionado.set({ ...d, activo: false });
        this.mostrarExito(`${this.nombreCompleto(d)} quedó dado de baja. Sus grupos quedaron sin docente.`);
        this.cargarLista();
      },
      error: (e: HttpErrorResponse) => {
        this.guardando.set(false);
        this.mostrarError(this.textoError(e));
      },
    });
  }

  protected cancelar(): void {
    this.router.navigate(['/director']);
  }

  protected cerrarResultado(): void {
    this.resultado.set(null);
  }

  protected async copiar(expediente: string): Promise<void> {
    try {
      await navigator.clipboard.writeText(expediente);
      this.copiado.set(true);
    } catch {
      this.mostrarError('No se pudo copiar. Anota el expediente a mano.');
    }
  }

  protected nombreCompleto(d: { nombre: string; apellidoPaterno: string; apellidoMaterno: string }): string {
    return `${d.nombre} ${d.apellidoPaterno} ${d.apellidoMaterno}`.trim();
  }

  private registrar(): void {
    const datos = { ...this.datosDelFormulario(), contrasena: this.form.controls.contrasena.value };

    this.servicio.registrar(datos).subscribe({
      next: (r: RegistrarDocenteResponse) => {
        this.guardando.set(false);
        this.copiado.set(false);
        this.resultado.set({ expediente: r.expediente, nombre: this.nombreCompleto(datos) });
        this.form.reset();
        this.cargarLista();
      },
      error: (e: HttpErrorResponse) => {
        this.guardando.set(false);
        this.mostrarError(this.textoError(e));
      },
    });
  }

  private modificar(): void {
    const d = this.seleccionado();
    if (!d) {
      this.guardando.set(false);
      return;
    }
    const datos = this.datosDelFormulario();

    this.servicio.modificar(d.id, datos).subscribe({
      next: () => {
        this.guardando.set(false);
        this.seleccionado.set({ ...d, ...datos });
        this.mostrarExito(`Datos de ${this.nombreCompleto(datos)} actualizados.`);
        this.cargarLista();
      },
      error: (e: HttpErrorResponse) => {
        this.guardando.set(false);
        this.mostrarError(this.textoError(e));
      },
    });
  }

  // Arma la petición: espacios recortados, CURP en mayúsculas y teléfono 2 vacío como null.
  private datosDelFormulario(): DatosDocente {
    const v = this.form.getRawValue();
    return {
      nombre: v.nombre.trim(),
      apellidoPaterno: v.apellidoPaterno.trim(),
      apellidoMaterno: v.apellidoMaterno.trim(),
      curp: v.curp.trim().toUpperCase(),
      fechaNacimiento: v.fechaNacimiento,
      correo: v.correo.trim(),
      telefono1: v.telefono1.trim(),
      telefono2: v.telefono2.trim() || null,
    };
  }

  private llenarFormulario(d: Docente): void {
    this.form.reset({
      nombre: d.nombre,
      apellidoPaterno: d.apellidoPaterno,
      apellidoMaterno: d.apellidoMaterno,
      curp: d.curp,
      fechaNacimiento: d.fechaNacimiento.slice(0, 10),
      correo: d.correo,
      telefono1: d.telefono1,
      telefono2: d.telefono2 ?? '',
      contrasena: '',
    });
  }

  private cargarLista(): void {
    this.servicio.listar(this.soloActivos()).subscribe({
      next: (l) => this.docentes.set(l),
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
