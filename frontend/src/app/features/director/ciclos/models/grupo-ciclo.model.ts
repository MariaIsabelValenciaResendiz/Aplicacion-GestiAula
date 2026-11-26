/** Grupo de un ciclo con su docente asignado (GET /api/director/ciclos/{id}/grupos). */
export interface GrupoCiclo {
  id: number;
  nombre: string;
  grado: number;

  // null cuando el grupo está vacante (sin docente).
  profesorId: number | null;
  profesor: string | null;

  totalAlumnos: number;
}
