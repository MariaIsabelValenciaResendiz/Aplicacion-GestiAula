/** Datos que el formulario envía a la API para registrar una asignatura. */
export interface NuevaAsignatura {
  idGrupo: number;
  nombre: string;
  pctActividades: number;
  pctExamenes: number;
  pctAsistencia: number;
}
