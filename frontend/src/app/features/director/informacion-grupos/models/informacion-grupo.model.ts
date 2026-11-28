/** Materia del grupo: una columna de la tabla. */
export interface MateriaGrupo {
  idAsignatura: number;
  nombre: string;
}

/** Calificaciones de un alumno en una materia. */
export interface CalificacionMateria {
  idAsignatura: number;

  // Siempre 5 valores, uno por bimestre. null = todavía sin calificación.
  bimestres: (number | null)[];
}

/** Alumno del grupo: una fila de la tabla. */
export interface AlumnoCalificaciones {
  idAlumno: number;
  numeroLista: number;

  // Nombre completo, ej. "Nombre Apellido Apellido".
  nombre: string;

  // En el mismo orden que "materias".
  calificaciones: CalificacionMateria[];
}

/** Información de un grupo (GET /api/director/grupos/{grupoId}/informacion). */
export interface InformacionGrupo {
  grupoId: number;

  // Ej. "1° A".
  grupo: string;

  // Ej. "2026-2027".
  ciclo: string;

  materias: MateriaGrupo[];
  alumnos: AlumnoCalificaciones[];
}
