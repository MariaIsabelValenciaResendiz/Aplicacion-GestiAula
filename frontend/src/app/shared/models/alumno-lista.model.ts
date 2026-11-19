/** Alumno de un grupo con su número de lista (respuesta de GET /alumnos?grupoId=). */
export interface AlumnoLista {
  idAlumno: number;
  numeroLista: number;
  nombre: string;
  apellido1: string;
}
