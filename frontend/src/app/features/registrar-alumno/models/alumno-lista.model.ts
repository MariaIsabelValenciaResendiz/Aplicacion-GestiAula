/** Una fila de la lista actual de alumnos del grupo. */
export interface AlumnoLista {
  idAlumno: number;

  // Se calcula por orden alfabético de apellidos; no se guarda en la base.
  numeroLista: number;

  nombre: string;

  // Apellido paterno, como lo muestra el diseño.
  apellido1: string;
}