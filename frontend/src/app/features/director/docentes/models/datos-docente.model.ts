/**
 * Datos personales del docente que se envían al modificar (PUT /api/director/docentes/{id}).
 * No llevan contraseña ni expediente: el expediente lo genera el sistema y no cambia.
 */
export interface DatosDocente {
  nombre: string;
  apellidoPaterno: string;
  apellidoMaterno: string;
  curp: string;

  // Formato aaaa-mm-dd, que es el que entrega el campo de fecha.
  fechaNacimiento: string;

  correo: string;
  telefono1: string;
  telefono2: string | null;
}
