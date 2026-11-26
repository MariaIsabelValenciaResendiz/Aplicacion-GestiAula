/** Actividad o examen calificado, con el nombre de su materia. */
export interface TrabajoAlumno {
  asignatura: string;
  nombre: string;

  // Llega como "2026-08-24T00:00:00"; solo importa la parte de la fecha.
  fecha: string;
  calificacion: number;
}

/** Asistencias de un mes. "etiqueta" ya viene armada, ej. "agosto 2026". */
export interface AsistenciaMes {
  anio: number;
  mes: number;
  etiqueta: string;
  presentes: number;
  faltas: number;
  retardos: number;
}

/** Información de un alumno (GET /api/director/alumnos/{id}). */
export interface AlumnoDetalle {
  idAlumno: number;
  expediente: string;
  nombre: string;
  curp: string;
  direccion: string;

  // Llega como "2016-03-14T00:00:00"; solo importa la parte de la fecha.
  fechaNacimiento: string;

  // Posición del alumno en su grupo.
  numeroLista: number;

  // Ej. "1° A".
  grupo: string;
  ciclo: string | null;

  // null si el grupo todavía no tiene docente.
  profesor: string | null;

  actividades: TrabajoAlumno[];
  examenes: TrabajoAlumno[];
  asistenciasPorMes: AsistenciaMes[];
}
