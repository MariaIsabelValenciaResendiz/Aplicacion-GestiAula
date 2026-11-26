/**
 * Docente activo para la lista desplegable de asignación
 * (GET /api/director/docentes?soloActivos=true). Solo se usan los campos que se muestran.
 */
export interface DocenteOpcion {
  id: number;
  expediente: string;
  nombre: string;
  apellidoPaterno: string;
  apellidoMaterno: string;
}
