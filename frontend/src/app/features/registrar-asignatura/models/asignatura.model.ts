/** Asignatura tal como la devuelve la API (una fila de "Asignaturas registradas"). */
export interface Asignatura {
  idAsig: number;
  nombre: string;
  pctActividades: number;
  pctExamenes: number;
  pctAsistencia: number;
}
