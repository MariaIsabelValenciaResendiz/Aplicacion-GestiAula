/** Docente tal como lo devuelve la lista (GET /api/director/docentes). Una fila de la tabla. */
export interface DocenteLista {
  id: number;
  expediente: string;
  nombre: string;
  apellidoPaterno: string;
  apellidoMaterno: string;
  correo: string;
  activo: boolean;
}
