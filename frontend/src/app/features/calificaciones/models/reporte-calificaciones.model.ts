/** Encabezado de una columna: una actividad o un examen (fecha como yyyy-mm-dd). */
export interface ColumnaTrabajo {
  nombre: string;
  fecha: string;
}

/** Una fila de la tabla: un alumno con sus notas, promedios y calificación final. */
export interface FilaCalificaciones {
  idAlumno: number;
  numeroLista: number;
  nombre: string;
  /** Una nota por columna, en el mismo orden; null = sin calificación. */
  notasActividades: (number | null)[];
  notasExamenes: (number | null)[];
  promedioActividades: number | null;
  promedioExamenes: number | null;
  porcentajeAsistencia: number | null;
  calificacionFinal: number;
  aprobado: boolean;
}

/** Datos de las cuatro tarjetas de resumen. */
export interface ResumenCalificaciones {
  promedioGrupal: number | null;
  mejorPromedio: number | null;
  alumnosAprobados: number;
  totalAlumnos: number;
  asistenciaPromedio: number | null;
}

/** Respuesta de GET /calificaciones. */
export interface ReporteCalificaciones {
  materia: string;
  periodo: string;
  pctActividades: number;
  pctExamenes: number;
  pctAsistencia: number;
  actividades: ColumnaTrabajo[];
  examenes: ColumnaTrabajo[];
  filas: FilaCalificaciones[];
  resumen: ResumenCalificaciones;
}
