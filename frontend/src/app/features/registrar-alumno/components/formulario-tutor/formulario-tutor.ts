import { Component, input, output } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';

/**
 * Componente hijo: formulario con los datos del tutor.
 * El componente padre (Registrar alumno) le entrega el grupo de controles
 * y se entera cuando el usuario guarda o cancela.
 */
@Component({
  selector: 'app-formulario-tutor',
  imports: [ReactiveFormsModule],
  templateUrl: './formulario-tutor.html',
  styleUrl: './formulario-tutor.css',
})
export class FormularioTutor {
  // Controles del tutor, creados por el padre.
  readonly formulario = input.required<FormGroup>();

  // Eventos hacia el padre.
  readonly guardar = output<void>();
  readonly cancelar = output<void>();

  // Revisa los campos antes de avisar al padre. Si hay errores, no se cierra.
  protected alGuardar(): void {
    const grupo = this.formulario();
    grupo.markAllAsTouched();
    if (grupo.invalid) return;
    this.guardar.emit();
  }

  // Texto de error de un campo, solo si ya fue tocado.
  protected mensaje(campo: string): string | null {
    const control = this.formulario().get(campo);
    if (!control || !(control.touched || control.dirty) || !control.errors) return null;

    if (control.errors['servidor']) return control.errors['servidor'];
    if (control.errors['required']) return 'Campo obligatorio.';
    if (control.errors['maxlength']) return `Máximo ${control.errors['maxlength'].requiredLength} caracteres.`;
    if (control.errors['pattern'])
      return campo === 'curp' ? 'El CURP debe tener 18 caracteres (letras y números).' : 'Debe tener 10 dígitos.';
    return 'Dato inválido.';
  }
}