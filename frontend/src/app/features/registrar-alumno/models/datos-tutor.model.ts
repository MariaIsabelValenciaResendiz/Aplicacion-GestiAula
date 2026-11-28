/** Datos del tutor, que se capturan dentro de Registrar alumno. */
export interface DatosTutor {
  nombre: string;
  apellido1: string;
  apellido2: string;
  curp: string;
  telefono1: string;

  // Opcional: si no se escribe, se manda null.
  telefono2: string | null;

  direccion: string;
}