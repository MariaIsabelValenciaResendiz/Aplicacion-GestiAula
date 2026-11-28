/** Respuesta de la API al restablecer la contraseña de un Tutor. */
export interface RestablecerContrasenaResponse {
  idAlumno: number;

  // Usuario del Tutor: es el expediente del alumno.
  usuario: string;

  // Contraseña nueva. Solo se recibe esta vez: en la base queda únicamente su hash.
  passwordTemporal: string;
}
