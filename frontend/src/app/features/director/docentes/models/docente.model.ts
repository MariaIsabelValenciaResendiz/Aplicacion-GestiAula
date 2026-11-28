/**
 * Docente completo, buscado por expediente (GET /api/director/docentes/{expediente}).
 * Sirve para llenar solo los formularios de Modificar y Dar de baja.
 */
export interface Docente {
  id: number;
  expediente: string;
  nombre: string;
  apellidoPaterno: string;
  apellidoMaterno: string;
  curp: string;

  // Formato aaaa-mm-dd.
  fechaNacimiento: string;

  correo: string;
  telefono1: string;
  telefono2: string | null;
  activo: boolean;
}
