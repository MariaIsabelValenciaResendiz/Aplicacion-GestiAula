/** Renglón de la lista de resultados (GET /api/director/alumnos?busqueda=). */
export interface AlumnoResumen {
  idAlumno: number;
  expediente: string;

  // Nombre completo, ej. "Nombre Apellido Apellido".
  nombre: string;

  // Ej. "1° A".
  grupo: string;

  // Ej. "2026-2027". null si el grupo no tiene ciclo.
  ciclo: string | null;
}
