import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';

import { FormularioTutor } from './components/formulario-tutor/formulario-tutor';
import { AlumnoLista } from './models/alumno-lista.model';
import { Grupo } from './models/grupo.model';
import { RegistrarAlumnoRequest } from './models/registrar-alumno-request.model';
import { RegistrarAlumnoResponse } from './models/registrar-alumno-response.model';
import { RestablecerContrasenaResponse } from './models/restablecer-contrasena-response.model';
import { RegistrarAlumnoService } from './services/registrar-alumno.service';

// CURP: 18 letras o números. Teléfono: 10 dígitos. Son las mismas reglas del backend.
const CURP = /^[A-Za-z0-9]{18}$/;
const TELEFONO = /^\d{10}$/;

/**
 * ViewModel (MVVM) de la pantalla Registrar alumno.
 * Guarda el estado de la pantalla y las acciones del usuario;
 * para hablar con la API usa el servicio (el Modelo).
 */
@Component({
  selector: 'app-registrar-alumno',
  imports: [ReactiveFormsModule, FormularioTutor],
  templateUrl: './registrar-alumno.html',
  styleUrl: './registrar-alumno.css',
})
export class RegistrarAlumno {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly servicio = inject(RegistrarAlumnoService);
  private readonly router = inject(Router);

  // Estado de la pantalla. Son signals: al cambiar, Angular redibuja la vista.
  protected readonly grupos = signal<Grupo[]>([]);
  protected readonly lista = signal<AlumnoLista[]>([]);
  protected readonly guardando = signal(false);
  protected readonly aviso = signal<string | null>(null);
  protected readonly resultado = signal<RegistrarAlumnoResponse | null>(null);
  protected readonly copiado = signal(false);
  protected readonly mostrarTutor = signal(false);

  // Restablecer la contraseña del Tutor: primero se confirma, luego se muestra la contraseña nueva.
  protected readonly porRestablecer = signal<AlumnoLista | null>(null);
  protected readonly reiniciando = signal(false);
  protected readonly reinicio = signal<RestablecerContrasenaResponse | null>(null);
  protected readonly nombreReinicio = signal('');

  // Fecha de hoy (aaaa-mm-dd) para que no se pueda elegir una fecha de nacimiento futura.
  protected readonly hoy = (() => {
    const d = new Date();
    return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;
  })();

  // Formulario: refleja el JSON que espera la API. Los límites son los de la base de datos.
  protected readonly form = this.fb.group({
    idGrupo: [0, [Validators.min(1)]],
    nombre: ['', [Validators.required, Validators.maxLength(40)]],
    apellido1: ['', [Validators.required, Validators.maxLength(25)]],
    apellido2: ['', [Validators.required, Validators.maxLength(25)]],
    curp: ['', [Validators.required, Validators.pattern(CURP)]],
    fechaNacimiento: ['', [Validators.required]],
    direccion: ['', [Validators.required, Validators.maxLength(120)]],
    tutor: this.fb.group({
      nombre: ['', [Validators.required, Validators.maxLength(40)]],
      apellido1: ['', [Validators.required, Validators.maxLength(25)]],
      apellido2: ['', [Validators.required, Validators.maxLength(25)]],
      curp: ['', [Validators.required, Validators.pattern(CURP)]],
      telefono1: ['', [Validators.required, Validators.pattern(TELEFONO)]],
      telefono2: ['', [Validators.pattern(TELEFONO)]],
      direccion: ['', [Validators.required, Validators.maxLength(200)]],
    }),
  });

  constructor() {
    // Cada vez que se elige un grupo, se carga su lista de alumnos.
    this.form.controls.idGrupo.valueChanges.subscribe((id) => this.cargarLista(id));

    // Al abrir la pantalla se piden los grupos del profesor.
    this.servicio.obtenerGrupos().subscribe({
      next: (grupos) => {
        this.grupos.set(grupos);
        // Si el profesor tiene un solo grupo, se elige solo.
        if (grupos.length === 1) this.form.controls.idGrupo.setValue(grupos[0].idGrupo);
      },
      error: (e: HttpErrorResponse) => this.aviso.set(this.textoError(e)),
    });
  }

  protected etiquetaGrupo(g: Grupo): string {
    return `${g.grado}° ${g.nombre}`;
  }

  // Texto de error de un campo del alumno, solo si ya fue tocado.
  protected mensaje(campo: string): string | null {
    const control = this.form.get(campo);
    if (!control || !(control.touched || control.dirty) || !control.errors) return null;

    if (control.errors['servidor']) return control.errors['servidor'];
    if (control.errors['required']) return 'Campo obligatorio.';
    if (control.errors['min']) return 'Selecciona un grupo.';
    if (control.errors['maxlength']) return `Máximo ${control.errors['maxlength'].requiredLength} caracteres.`;
    if (control.errors['pattern']) return 'El CURP debe tener 18 caracteres (letras y números).';
    return 'Dato inválido.';
  }

  // ¿El tutor ya tiene todos sus datos correctos?
  protected tutorCompleto(): boolean {
    return this.form.controls.tutor.valid;
  }

  protected nombreTutor(): string {
    const t = this.form.controls.tutor.value;
    return `${t.nombre ?? ''} ${t.apellido1 ?? ''}`.trim();
  }

  // El formulario del tutor avisó que guardó: se cierra la ventana.
  protected cerrarTutor(): void {
    this.mostrarTutor.set(false);
  }

  protected guardar(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      this.aviso.set(
        this.tutorCompleto()
          ? 'Revisa los campos marcados en rojo.'
          : 'Revisa los campos marcados y registra los datos del tutor.',
      );
      return;
    }

    this.aviso.set(null);
    this.guardando.set(true);

    // Se arma la petición: espacios recortados, CURP en mayúsculas y teléfono 2 vacío como null.
    const v = this.form.getRawValue();
    const datos: RegistrarAlumnoRequest = {
      idGrupo: Number(v.idGrupo),
      nombre: v.nombre.trim(),
      apellido1: v.apellido1.trim(),
      apellido2: v.apellido2.trim(),
      curp: v.curp.trim().toUpperCase(),
      fechaNacimiento: v.fechaNacimiento,
      direccion: v.direccion.trim(),
      tutor: {
        nombre: v.tutor.nombre.trim(),
        apellido1: v.tutor.apellido1.trim(),
        apellido2: v.tutor.apellido2.trim(),
        curp: v.tutor.curp.trim().toUpperCase(),
        telefono1: v.tutor.telefono1.trim(),
        telefono2: v.tutor.telefono2.trim() || null,
        direccion: v.tutor.direccion.trim(),
      },
    };

    this.servicio.registrar(datos).subscribe({
      next: (respuesta) => {
        this.guardando.set(false);
        this.copiado.set(false);
        this.resultado.set(respuesta); // abre la ventana con el expediente
        this.limpiar();
        this.cargarLista(datos.idGrupo);
      },
      error: (e: HttpErrorResponse) => {
        this.guardando.set(false);
        this.aplicarErrores(e);
      },
    });
  }

  // Deja el formulario en blanco, pero conserva el grupo elegido.
  protected limpiar(): void {
    const grupo = this.form.controls.idGrupo.value;
    this.form.reset({ idGrupo: grupo }, { emitEvent: false });
    this.mostrarTutor.set(false);
    this.aviso.set(null);
  }

  protected cancelar(): void {
    this.router.navigate(['/profesor']);
  }

  protected cerrarResultado(): void {
    this.resultado.set(null);
  }

  protected async copiar(r: RegistrarAlumnoResponse): Promise<void> {
    const texto = `Usuario: ${r.usuarioTutor}\nContraseña temporal: ${r.passwordTemporal}`;
    try {
      await navigator.clipboard.writeText(texto);
      this.copiado.set(true);
    } catch {
      this.aviso.set('No se pudo copiar. Anota los datos a mano.');
    }
  }

  // Paso 1: el profesor elige un alumno y se le pide confirmar.
  protected pedirRestablecer(alumno: AlumnoLista): void {
    this.aviso.set(null);
    this.porRestablecer.set(alumno);
  }

  protected cancelarRestablecer(): void {
    this.porRestablecer.set(null);
  }

  // Paso 2: confirmado, la API genera la contraseña nueva y se muestra una sola vez.
  protected confirmarRestablecer(): void {
    const alumno = this.porRestablecer();
    if (!alumno || this.reiniciando()) return;

    this.reiniciando.set(true);
    this.servicio.restablecerContrasena(alumno.idAlumno).subscribe({
      next: (respuesta) => {
        this.reiniciando.set(false);
        this.porRestablecer.set(null);
        this.copiado.set(false);
        this.nombreReinicio.set(`${alumno.nombre} ${alumno.apellido1}`);
        this.reinicio.set(respuesta);
      },
      error: (e: HttpErrorResponse) => {
        this.reiniciando.set(false);
        this.porRestablecer.set(null);
        this.aviso.set(this.textoError(e));
      },
    });
  }

  protected cerrarReinicio(): void {
    this.reinicio.set(null);
  }

  protected async copiarReinicio(r: RestablecerContrasenaResponse): Promise<void> {
    const texto = `Usuario: ${r.usuario}\nContraseña nueva: ${r.passwordTemporal}`;
    try {
      await navigator.clipboard.writeText(texto);
      this.copiado.set(true);
    } catch {
      this.aviso.set('No se pudo copiar. Anota los datos a mano.');
    }
  }

  private cargarLista(idGrupo: number): void {
    if (!idGrupo) {
      this.lista.set([]);
      return;
    }
    this.servicio.obtenerAlumnos(idGrupo).subscribe({
      next: (alumnos) => this.lista.set(alumnos),
      error: (e: HttpErrorResponse) => this.aviso.set(this.textoError(e)),
    });
  }

  // Si la API responde 400, pone cada error junto a su campo.
  private aplicarErrores(e: HttpErrorResponse): void {
    const errores = e.status === 400 ? (e.error?.errors as Record<string, string[]> | undefined) : undefined;
    if (!errores) {
      this.aviso.set(this.textoError(e));
      return;
    }

    const sueltos: string[] = [];
    for (const [campo, mensajes] of Object.entries(errores)) {
      const control = this.form.get(campo);
      if (control) {
        control.setErrors({ servidor: mensajes[0] });
        control.markAsTouched();
        if (campo.startsWith('tutor')) this.mostrarTutor.set(true); // el error es del tutor
      } else {
        sueltos.push(mensajes[0]);
      }
    }
    this.aviso.set(sueltos.length ? sueltos.join(' ') : 'Revisa los campos marcados en rojo.');
  }

  private textoError(e: HttpErrorResponse): string {
    if (e.status === 0) return 'No hay conexión con el servidor. Verifica que la API esté corriendo.';
    return e.error?.title ?? 'No se pudo completar la operación.';
  }
}
