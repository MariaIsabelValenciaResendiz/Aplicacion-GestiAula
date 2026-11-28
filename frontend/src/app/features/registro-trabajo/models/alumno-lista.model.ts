/** Alumno del grupo que se va a calificar (respuesta de GET /alumnos?grupoId=). */
export interface AlumnoLista {
  idAlumno: number;
  numeroLista: number;
  nombre: string;
  apellido1: string;
}
