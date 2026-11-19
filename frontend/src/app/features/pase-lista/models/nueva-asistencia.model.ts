import { EstadoAsistencia } from './estado-asistencia.model';

/** Estado de un alumno en una fecha (una fila de la tabla). */
export interface RegistroAsistencia {
  idAlumno: number;
  estado: EstadoAsistencia;
}

/**
 * Datos que la pantalla envía a la API (POST /asistencias).
 * La fecha va como "aaaa-mm-dd". Un solo envío guarda a todo el grupo.
 */
export interface NuevaAsistencia {
  fecha: string;
  idGrupo: number;
  registros: RegistroAsistencia[];
}
