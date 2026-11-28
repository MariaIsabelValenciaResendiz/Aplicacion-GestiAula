import { TipoTrabajo } from './tipo-trabajo.model';

/** Calificación de un alumno dentro del trabajo (una fila de la tabla de la derecha). */
export interface CalificacionAlumno {
  idAlumno: number;
  calificacion: number;
}

/**
 * Datos que la pantalla envía a la API (POST /trabajos).
 * La fecha va como "aaaa-mm-dd". Un solo envío guarda a todos los alumnos del grupo.
 */
export interface NuevoTrabajo {
  tipo: TipoTrabajo;
  idAsignatura: number;
  fecha: string;
  nombre: string;
  calificaciones: CalificacionAlumno[];
}
