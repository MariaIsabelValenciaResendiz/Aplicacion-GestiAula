import { DatosDocente } from './datos-docente.model';

/** Lo que se envía para registrar un docente (POST /api/director/docentes): sus datos y su contraseña. */
export interface RegistrarDocenteRequest extends DatosDocente {
  // De 8 a 72 caracteres. La API guarda solo el hash.
  contrasena: string;
}
