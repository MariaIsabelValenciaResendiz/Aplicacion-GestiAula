/**
 * Grupo de un ciclo para la lista desplegable (GET /api/director/ciclos/{id}/grupos).
 * Solo se usan los campos que necesita esta pantalla.
 */
export interface GrupoOpcion {
  id: number;
  nombre: string;
  grado: number;
}
